using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Payments.Payment;

namespace Ticketak.Domain.Payments.Events.Payment;

public sealed record PaymentProcessingStartedEvent(
    Guid PaymentId,
    Guid BookingId,
    PaymentMethod Method) : DomainEvent;