using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Common.ValueObjects;

namespace Ticketak.Domain.Payments.Events.Payment;

public sealed record PaymentSucceededEvent(
    Guid PaymentId,
    Guid UserId,
    Guid BookingId,
    Money Amount) : DomainEvent;