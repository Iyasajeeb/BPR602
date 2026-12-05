using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Booking.Events;

public sealed record SeatHoldReleasedEvent(
    Guid SeatHoldId,
    Guid UserId,
    Guid ScreeningId) : DomainEvent;