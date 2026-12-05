
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Events.Payment;

namespace Ticketak.Domain.Payments.Payment;

public sealed class Payment : AggregateRoot
{
    private readonly List<PaymentAllocation> _allocations = [];

    public Guid UserId { get; private set; }

    public Guid BookingId { get; private set; }

    public Money Amount { get; private set; } = null!;

    public PaymentMethod Method { get; private set; }

    public PaymentStatus Status { get; private set; }

    public string? ProviderReference { get; private set; }

    public string IdempotencyKey { get; private set; } = string.Empty;

    public string? FailureReason { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? ProcessingStartedAtUtc { get; private set; }

    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public IReadOnlyCollection<PaymentAllocation> Allocations =>
        _allocations.AsReadOnly();

    private Payment()
    {
    }

    private Payment(
        Guid userId,
        Guid bookingId,
        Money amount,
        PaymentMethod method,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        UserId = userId;
        BookingId = bookingId;
        Amount = amount;
        Method = method;
        IdempotencyKey = idempotencyKey;
        CreatedAtUtc = createdAtUtc;
        Status = PaymentStatus.Pending;
    }

    public static Result<Payment> Create(
        Guid userId,
        Guid bookingId,
        Money amount,
        PaymentMethod method,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        if (userId == Guid.Empty)
            return Result<Payment>.Failure(PaymentErrors.UserRequired);

        if (bookingId == Guid.Empty)
            return Result<Payment>.Failure(PaymentErrors.BookingRequired);

        if (amount is null || !amount.IsPositive)
            return Result<Payment>.Failure(PaymentErrors.InvalidAmount);

        if (!Enum.IsDefined(method))
            return Result<Payment>.Failure(PaymentErrors.InvalidPaymentMethod);

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result<Payment>.Failure(PaymentErrors.IdempotencyKeyRequired);

        if (!IsUtc(createdAtUtc))
            return Result<Payment>.Failure(PaymentErrors.InvalidTimestamp);

        var payment = new Payment(
            userId,
            bookingId,
            amount,
            method,
            idempotencyKey.Trim(),
            createdAtUtc);

        payment.RaiseDomainEvent(
            new PaymentCreatedEvent(
                payment.Id,
                payment.UserId,
                payment.BookingId,
                payment.Amount,
                payment.Method));

        return Result<Payment>.Success(payment);
    }

    public Result AddAllocation(
        Guid ticketId,
        Money amount)
    {
        if (Status != PaymentStatus.Pending)
            return Result.Failure(PaymentErrors.InvalidAllocation);

        if (ticketId == Guid.Empty ||
            amount is null ||
            !amount.IsPositive)
        {
            return Result.Failure(PaymentErrors.InvalidAllocation);
        }

        if (amount.CurrencyCode != Amount.CurrencyCode)
            return Result.Failure(PaymentErrors.CurrencyMismatch);

        // A payment can allocate to a ticket only once.
        // The same ticket can still receive allocations from other payments.
        if (_allocations.Any(x => x.TicketId == ticketId))
            return Result.Failure(PaymentErrors.AllocationAlreadyExists);

        var allocatedAmount = _allocations.Sum(x => x.Amount.Amount);

        if (allocatedAmount + amount.Amount > Amount.Amount)
            return Result.Failure(PaymentErrors.AllocationExceedsPayment);

        _allocations.Add(
            new PaymentAllocation(Id, ticketId, amount));

        return Result.Success();
    }

    public Result StartProcessing(
        DateTimeOffset processingStartedAtUtc,
        string? providerReference = null)
    {
        if (Status != PaymentStatus.Pending)
            return Result.Failure(PaymentErrors.CannotStartProcessing);

        if (!IsUtc(processingStartedAtUtc) ||
            processingStartedAtUtc < CreatedAtUtc)
        {
            return Result.Failure(PaymentErrors.InvalidTimestamp);
        }

        if (_allocations.Count == 0)
            return Result.Failure(PaymentErrors.AllocationRequired);

        var allocatedAmount = _allocations.Sum(x => x.Amount.Amount);

        if (allocatedAmount != Amount.Amount)
            return Result.Failure(PaymentErrors.AllocationsMustCoverPayment);

        if (Method != PaymentMethod.InAppWallet &&
            string.IsNullOrWhiteSpace(providerReference))
        {
            return Result.Failure(PaymentErrors.ProviderReferenceRequired);
        }

        Status = PaymentStatus.Processing;
        ProcessingStartedAtUtc = processingStartedAtUtc;
        ProviderReference = string.IsNullOrWhiteSpace(providerReference)
            ? null
            : providerReference.Trim();

        RaiseDomainEvent(
            new PaymentProcessingStartedEvent(
                Id,
                BookingId,
                Method));

        return Result.Success();
    }

    public Result MarkSucceeded(DateTimeOffset completedAtUtc)
    {
        if (Status != PaymentStatus.Processing)
            return Result.Failure(PaymentErrors.CannotComplete);

        if (!IsValidCompletionTime(completedAtUtc))
            return Result.Failure(PaymentErrors.InvalidTimestamp);

        Status = PaymentStatus.Succeeded;
        CompletedAtUtc = completedAtUtc;

        RaiseDomainEvent(
            new PaymentSucceededEvent(
                Id,
                UserId,
                BookingId,
                Amount));

        return Result.Success();
    }

    public Result MarkFailed(
        string failureReason,
        DateTimeOffset completedAtUtc)
    {
        if (Status != PaymentStatus.Processing)
            return Result.Failure(PaymentErrors.CannotFail);

        if (string.IsNullOrWhiteSpace(failureReason))
            return Result.Failure(PaymentErrors.FailureReasonRequired);

        if (!IsValidCompletionTime(completedAtUtc))
            return Result.Failure(PaymentErrors.InvalidTimestamp);

        Status = PaymentStatus.Failed;
        FailureReason = failureReason.Trim();
        CompletedAtUtc = completedAtUtc;

        RaiseDomainEvent(
            new PaymentFailedEvent(
                Id,
                BookingId,
                FailureReason));

        return Result.Success();
    }

    public Result Cancel(DateTimeOffset cancelledAtUtc)
    {
        if (Status is not (PaymentStatus.Pending or PaymentStatus.Processing))
            return Result.Failure(PaymentErrors.CannotCancel);

        if (!IsValidCompletionTime(cancelledAtUtc))
            return Result.Failure(PaymentErrors.InvalidTimestamp);

        Status = PaymentStatus.Cancelled;
        CompletedAtUtc = cancelledAtUtc;

        return Result.Success();
    }

    public Result Expire(DateTimeOffset expiredAtUtc)
    {
        if (Status is not (PaymentStatus.Pending or PaymentStatus.Processing))
            return Result.Failure(PaymentErrors.CannotExpire);

        if (!IsValidCompletionTime(expiredAtUtc))
            return Result.Failure(PaymentErrors.InvalidTimestamp);

        Status = PaymentStatus.Expired;
        CompletedAtUtc = expiredAtUtc;

        return Result.Success();
    }

    private bool IsValidCompletionTime(DateTimeOffset value)
    {
        if (!IsUtc(value))
            return false;

        var minimumTime = ProcessingStartedAtUtc ?? CreatedAtUtc;

        return value >= minimumTime;
    }

    private static bool IsUtc(DateTimeOffset value) =>
        value.Offset == TimeSpan.Zero;
}
