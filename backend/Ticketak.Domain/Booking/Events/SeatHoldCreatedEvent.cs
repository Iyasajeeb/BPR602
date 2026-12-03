
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Booking.Events;

public sealed record SeatHoldCreatedEvent(
    Guid SeatHoldId,
    Guid UserId,
    Guid ScreeningId,
    DateTimeOffset ExpiresAtUtc) : DomainEvent;
