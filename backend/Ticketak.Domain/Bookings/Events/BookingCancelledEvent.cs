
using Ticketak.Domain.Bookings.Booking;
using Ticketak.Domain.Common.Events;

namespace Ticketak.Domain.Booking.Events;

public sealed record BookingCancelledEvent(
    Guid BookingId,
    Guid UserId,
    Guid ScreeningId,
    BookingCancellationReason Reason) : DomainEvent;
