using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Payments.Events.Refund;

public sealed record RefundFailedEvent(
    Guid RefundId,
    Guid PaymentId,
    string FailureReason) : DomainEvent;