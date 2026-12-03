
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Booking.Booking;

public static class BookingErrors
{
    public static readonly Error UserRequired =
        Error.Validation(
            "Booking.UserRequired",
            "User ID is required.");

    public static readonly Error ScreeningRequired =
        Error.Validation(
            "Booking.ScreeningRequired",
            "Screening ID is required.");

    public static readonly Error SeatHoldRequired =
        Error.Validation(
            "Booking.SeatHoldRequired",
            "Seat hold ID is required.");

    public static readonly Error AlreadyConfirmed =
        Error.Conflict(
            "Booking.AlreadyConfirmed",
            "The booking is already confirmed.");

    public static readonly Error AlreadyCancelled =
        Error.Conflict(
            "Booking.AlreadyCancelled",
            "The booking is already cancelled.");

    public static readonly Error AlreadyExpired =
        Error.Conflict(
            "Booking.AlreadyExpired",
            "The booking has already expired.");

    public static readonly Error CannotConfirm =
        Error.Conflict(
            "Booking.CannotConfirm",
            "Only pending bookings can be confirmed.");
    public static readonly Error CannotUseTicket =
    Error.Conflict(
        "Booking.CannotUseTicket",
        "Tickets can only be used after the booking is confirmed.");

    public static readonly Error CannotCancel =
        Error.Conflict(
            "Booking.CannotCancel",
            "This booking cannot be cancelled in its current state.");

    public static readonly Error CannotExpire =
        Error.Conflict(
            "Booking.CannotExpire",
            "Only pending bookings can expire.");

    public static readonly Error InvalidTimestamp =
        Error.Validation(
            "Booking.InvalidTimestamp",
            "The supplied timestamp is invalid.");

    public static readonly Error InvalidCancellationReason =
        Error.Validation(
            "Booking.InvalidCancellationReason",
            "A valid cancellation reason is required.");
   
    public static readonly Error TicketIdRequired =
    Error.Validation(
        "Booking.TicketIdRequired",
        "Ticket ID is required.");

    public static readonly Error TicketNotFound =
        Error.NotFound(
            "Booking.TicketNotFound",
            "The ticket does not belong to this booking.");

    public static readonly Error SeatAlreadyTicketed =
        Error.Conflict(
            "Booking.SeatAlreadyTicketed",
            "A ticket has already been issued for this seat.");

    public static readonly Error DuplicateQrTokenHash =
        Error.Conflict(
            "Booking.DuplicateQrTokenHash",
            "The QR token hash is already used by another ticket.");

    public static readonly Error CannotExpireWithUsedTickets =
        Error.Conflict(
            "Booking.CannotExpireWithUsedTickets",
            "A booking containing a used ticket cannot expire.");
}
