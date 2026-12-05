
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Events.Wallet;

namespace Ticketak.Domain.Payments.Wallet;

public sealed class Wallet : AggregateRoot
{
    public Guid UserId { get; private set; }

    public Money Balance { get; private set; } = null!;

    public WalletStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private Wallet()
    {
    }

    private Wallet(
        Guid userId,
        Money initialBalance,
        DateTimeOffset createdAtUtc)
    {
        UserId = userId;
        Balance = initialBalance;
        CreatedAtUtc = createdAtUtc;
        Status = WalletStatus.Active;
    }

    public static Result<Wallet> Create(
        Guid userId,
        string currencyCode,
        DateTimeOffset createdAtUtc)
    {
        if (userId == Guid.Empty)
            return Result<Wallet>.Failure(WalletErrors.UserRequired);

        if (createdAtUtc.Offset != TimeSpan.Zero)
            return Result<Wallet>.Failure(WalletErrors.InvalidTimestamp);

        var zeroBalanceResult = Money.Create(0, currencyCode);

        if (zeroBalanceResult.IsFailure)
            return Result<Wallet>.Failure(zeroBalanceResult.Errors);

        return Result<Wallet>.Success(
            new Wallet(
                userId,
                zeroBalanceResult.Value,
                createdAtUtc));
    }

    public Result<WalletTransaction> CreditDeposit(
        Money amount,
        Guid paymentId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        return Credit(
            amount,
            paymentId,
            idempotencyKey,
            createdAtUtc,
            WalletTransactionType.Deposit);
    }

    public Result<WalletTransaction> CreditRefund(
        Money amount,
        Guid refundId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        return Credit(
            amount,
            refundId,
            idempotencyKey,
            createdAtUtc,
            WalletTransactionType.Refund);
    }

    public Result<WalletTransaction> DebitForBooking(
        Money amount,
        Guid paymentId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        var validation = ValidateTransaction(
            amount,
            paymentId,
            idempotencyKey,
            createdAtUtc,
            WalletTransactionType.BookingPayment);

        if (validation.IsFailure)
            return Result<WalletTransaction>.Failure(validation.Errors);

        if (Status != WalletStatus.Active)
            return Result<WalletTransaction>.Failure(WalletErrors.WalletNotActive);

        if (Balance.Amount < amount.Amount)
            return Result<WalletTransaction>.Failure(WalletErrors.InsufficientBalance);

        var newBalanceResult = Balance.Subtract(amount);

        if (newBalanceResult.IsFailure)
            return Result<WalletTransaction>.Failure(newBalanceResult.Errors);

        var transaction = new WalletTransaction(
            Id,
            WalletTransactionType.BookingPayment,
            amount,
            newBalanceResult.Value,
            paymentId,
            idempotencyKey.Trim(),
            createdAtUtc);

        Balance = newBalanceResult.Value;

        RaiseDomainEvent(
            new WalletDebitedEvent(
                Id,
                UserId,
                transaction.Id,
                paymentId,
                amount,
                Balance));

        return Result<WalletTransaction>.Success(transaction);
    }

    public Result Suspend()
    {
        if (Status != WalletStatus.Active)
            return Result.Failure(WalletErrors.CannotSuspend);

        var oldStatus = Status;
        Status = WalletStatus.Suspended;

        RaiseDomainEvent(
            new WalletStatusChangedEvent(
                Id,
                UserId,
                oldStatus,
                Status));

        return Result.Success();
    }

    public Result Activate()
    {
        if (Status != WalletStatus.Suspended)
            return Result.Failure(WalletErrors.CannotActivate);

        var oldStatus = Status;
        Status = WalletStatus.Active;

        RaiseDomainEvent(
            new WalletStatusChangedEvent(
                Id,
                UserId,
                oldStatus,
                Status));

        return Result.Success();
    }

    public Result Close()
    {
        if (Status is not (WalletStatus.Active or WalletStatus.Suspended))
            return Result.Failure(WalletErrors.CannotClose);

        if (!Balance.IsZero)
            return Result.Failure(WalletErrors.BalanceMustBeZero);

        var oldStatus = Status;
        Status = WalletStatus.Closed;

        RaiseDomainEvent(
            new WalletStatusChangedEvent(
                Id,
                UserId,
                oldStatus,
                Status));

        return Result.Success();
    }

    private Result<WalletTransaction> Credit(
        Money amount,
        Guid referenceId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc,
        WalletTransactionType transactionType)
    {
        var validation = ValidateTransaction(
            amount,
            referenceId,
            idempotencyKey,
            createdAtUtc,
            transactionType);

        if (validation.IsFailure)
            return Result<WalletTransaction>.Failure(validation.Errors);

        if (Status != WalletStatus.Active)
            return Result<WalletTransaction>.Failure(WalletErrors.WalletNotActive);

        var newBalanceResult = Balance.Add(amount);

        if (newBalanceResult.IsFailure)
            return Result<WalletTransaction>.Failure(newBalanceResult.Errors);

        var transaction = new WalletTransaction(
            Id,
            transactionType,
            amount,
            newBalanceResult.Value,
            referenceId,
            idempotencyKey.Trim(),
            createdAtUtc);

        Balance = newBalanceResult.Value;

        RaiseDomainEvent(
            new WalletCreditedEvent(
                Id,
                UserId,
                transaction.Id,
                transactionType,
                amount,
                Balance));

        return Result<WalletTransaction>.Success(transaction);
    }

    private Result ValidateTransaction(
        Money amount,
        Guid referenceId,
        string idempotencyKey,
        DateTimeOffset createdAtUtc,
        WalletTransactionType transactionType)
    {
        if (amount is null || !amount.IsPositive)
            return Result.Failure(WalletErrors.InvalidAmount);

        if (referenceId == Guid.Empty)
            return Result.Failure(WalletErrors.InvalidReference);

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result.Failure(WalletErrors.IdempotencyKeyRequired);

        if (!Enum.IsDefined(transactionType))
            return Result.Failure(WalletErrors.InvalidTransactionType);

        if (createdAtUtc.Offset != TimeSpan.Zero ||
            createdAtUtc < CreatedAtUtc)
        {
            return Result.Failure(WalletErrors.InvalidTimestamp);
        }

        if (amount.CurrencyCode != Balance.CurrencyCode)
            return Result.Failure(WalletErrors.CurrencyMismatch);

        return Result.Success();
    }
}