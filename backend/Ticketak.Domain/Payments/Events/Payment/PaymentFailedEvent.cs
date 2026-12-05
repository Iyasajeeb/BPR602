using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Payments.Events.Payment;

public sealed record PaymentFailedEvent(
    Guid PaymentId,
    Guid BookingId,
    string FailureReason) : DomainEvent;