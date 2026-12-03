
using Ticketak.Domain.Common.Events;
using Ticketak.Domain.Booking.Booking;

namespace Ticketak.Domain.Booking.Events;

public sealed record BookingCancelledEvent(
    Guid BookingId,
    Guid UserId,
    Guid ScreeningId,
    BookingCancellationReason Reason) : DomainEvent;
