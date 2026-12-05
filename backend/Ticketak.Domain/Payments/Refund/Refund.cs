
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Events.Refund;

namespace Ticketak.Domain.Payments.Refund;

public sealed class Refund : AggregateRoot
{
    public Guid UserId { get; private set; }

    public Guid PaymentId { get; private set; }

    public Guid PaymentAllocationId { get; private set; }

    public Guid TicketId { get; private set; }

    public Money Amount { get; private set; } = null!;

    public RefundDestination Destination { get; private set; }

    public RefundStatus Status { get; private set; }

    public string IdempotencyKey { get; private set; } = string.Empty;

    public string? ProviderReference { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? ProcessingStartedAtUtc { get; private set; }

    public DateTimeOffset? CompletedAtUtc { get; private set; }

    private Refund()
    {
    }

    private Refund(
        Guid userId,
        Guid paymentId,
        Guid paymentAllocationId,
        Guid ticketId,
        Money amount,
        RefundDestination destination,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        UserId = userId;
        PaymentId = paymentId;
        PaymentAllocationId = paymentAllocationId;
        TicketId = ticketId;
        Amount = amount;
        Destination = destination;
        IdempotencyKey = idempotencyKey;
        CreatedAtUtc = createdAtUtc;
        Status = RefundStatus.Pending;
    }

    public static Result<Refund> Create(
        Guid userId,
        Guid paymentId,
        Guid paymentAllocationId,
        Guid ticketId,
        Money amount,
        Money originalAllocationAmount,
        RefundDestination destination,
        string idempotencyKey,
        DateTimeOffset createdAtUtc)
    {
        if (userId == Guid.Empty)
            return Result<Refund>.Failure(RefundErrors.UserRequired);

        if (paymentId == Guid.Empty)
            return Result<Refund>.Failure(RefundErrors.PaymentRequired);

        if (paymentAllocationId == Guid.Empty)
            return Result<Refund>.Failure(RefundErrors.AllocationRequired);

        if (ticketId == Guid.Empty)
            return Result<Refund>.Failure(RefundErrors.TicketRequired);

        if (amount is null || !amount.IsPositive)
            return Result<Refund>.Failure(RefundErrors.InvalidAmount);

        if (originalAllocationAmount is null ||
            !originalAllocationAmount.IsPositive ||
            amount.CurrencyCode != originalAllocationAmount.CurrencyCode)
        {
            return Result<Refund>.Failure(RefundErrors.CurrencyMismatch);
        }

        if (amount.Amount > originalAllocationAmount.Amount)
            return Result<Refund>.Failure(RefundErrors.ExceedsAllocation);

        if (!Enum.IsDefined(destination))
            return Result<Refund>.Failure(RefundErrors.InvalidDestination);

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result<Refund>.Failure(RefundErrors.IdempotencyKeyRequired);

        if (!IsUtc(createdAtUtc))
            return Result<Refund>.Failure(RefundErrors.InvalidTimestamp);

        var refund = new Refund(
            userId,
            paymentId,
            paymentAllocationId,
            ticketId,
            amount,
            destination,
            idempotencyKey.Trim(),
            createdAtUtc);

        refund.RaiseDomainEvent(
            new RefundCreatedEvent(
                refund.Id,
                refund.PaymentId,
                refund.PaymentAllocationId,
                refund.TicketId,
                refund.Amount,
                refund.Destination));

        return Result<Refund>.Success(refund);
    }

    public Result StartProcessing(
        DateTimeOffset processingStartedAtUtc,
        string? providerReference = null)
    {
        if (Status != RefundStatus.Pending)
            return Result.Failure(RefundErrors.CannotStartProcessing);

        if (!IsUtc(processingStartedAtUtc) ||
            processingStartedAtUtc < CreatedAtUtc)
        {
            return Result.Failure(RefundErrors.InvalidTimestamp);
        }

        if (Destination == RefundDestination.OriginalPaymentMethod &&
            string.IsNullOrWhiteSpace(providerReference))
        {
            return Result.Failure(RefundErrors.ProviderReferenceRequired);
        }

        Status = RefundStatus.Processing;
        ProcessingStartedAtUtc = processingStartedAtUtc;
        ProviderReference = string.IsNullOrWhiteSpace(providerReference)
            ? null
            : providerReference.Trim();

        return Result.Success();
    }

    public Result MarkSucceeded(DateTimeOffset completedAtUtc)
    {
        if (Status != RefundStatus.Processing)
            return Result.Failure(RefundErrors.CannotComplete);

        if (!IsValidCompletionTime(completedAtUtc))
            return Result.Failure(RefundErrors.InvalidTimestamp);

        Status = RefundStatus.Succeeded;
        CompletedAtUtc = completedAtUtc;

        RaiseDomainEvent(
            new RefundSucceededEvent(
                Id,
                UserId,
                PaymentId,
                PaymentAllocationId,
                TicketId,
                Amount,
                Destination));

        return Result.Success();
    }

    public Result MarkFailed(
        string failureReason,
        DateTimeOffset completedAtUtc)
    {
        if (Status != RefundStatus.Processing)
            return Result.Failure(RefundErrors.CannotFail);

        if (string.IsNullOrWhiteSpace(failureReason))
            return Result.Failure(RefundErrors.FailureReasonRequired);

        if (!IsValidCompletionTime(completedAtUtc))
            return Result.Failure(RefundErrors.InvalidTimestamp);

        Status = RefundStatus.Failed;
        FailureReason = failureReason.Trim();
        CompletedAtUtc = completedAtUtc;

        RaiseDomainEvent(
            new RefundFailedEvent(
                Id,
                PaymentId,
                FailureReason));

        return Result.Success();
    }

    public Result Cancel(DateTimeOffset cancelledAtUtc)
    {
        if (Status != RefundStatus.Pending)
            return Result.Failure(RefundErrors.CannotCancel);

        if (!IsUtc(cancelledAtUtc) ||
            cancelledAtUtc < CreatedAtUtc)
        {
            return Result.Failure(RefundErrors.InvalidTimestamp);
        }

        Status = RefundStatus.Cancelled;
        CompletedAtUtc = cancelledAtUtc;

        return Result.Success();
    }

    private bool IsValidCompletionTime(DateTimeOffset value)
    {
        if (!IsUtc(value) || ProcessingStartedAtUtc is null)
            return false;

        return value >= ProcessingStartedAtUtc.Value;
    }

    private static bool IsUtc(DateTimeOffset value) =>
        value.Offset == TimeSpan.Zero;
}
