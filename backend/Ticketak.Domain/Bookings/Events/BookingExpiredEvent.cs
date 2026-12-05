using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Booking.Events;

public sealed record BookingExpiredEvent(
    Guid BookingId,
    Guid UserId,
    Guid ScreeningId) : DomainEvent;