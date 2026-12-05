using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Common.ValueObjects;
using Ticketak.Domain.Payments.Payment;

namespace Ticketak.Domain.Payments.Events.Payment;

public sealed record PaymentCreatedEvent(
    Guid PaymentId,
    Guid UserId,
    Guid BookingId,
    Money Amount,
    PaymentMethod Method) : DomainEvent;