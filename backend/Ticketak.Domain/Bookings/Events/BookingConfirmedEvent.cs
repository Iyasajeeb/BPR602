
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Booking.Events;

public sealed record BookingConfirmedEvent(
    Guid BookingId,
    Guid UserId,
    Guid ScreeningId) : DomainEvent;
