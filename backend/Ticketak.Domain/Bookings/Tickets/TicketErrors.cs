using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Booking.Tickets;

public static class TicketErrors
{
    public static Error BookingRequired =>
        Error.Validation(
            "Ticket.BookingRequired",
            "A booking is required.");

    public static Error ScreeningRequired =>
        Error.Validation(
            "Ticket.ScreeningRequired",
            "A screening is required.");

    public static Error SeatRequired =>
        Error.Validation(
            "Ticket.SeatRequired",
            "A seat is required.");

    public static Error InvalidPrice =>
        Error.Validation(
            "Ticket.InvalidPrice",
            "Ticket price must be greater than zero.");

    public static Error InvalidQrTokenHash =>
        Error.Validation(
            "Ticket.InvalidQrTokenHash",
            "A valid QR token hash is required.");

    public static Error InvalidTimestamp =>
        Error.Validation(
            "Ticket.InvalidTimestamp",
            "The supplied timestamp is invalid.");

    public static Error AlreadyUsed =>
        Error.Conflict(
            "Ticket.AlreadyUsed",
            "The ticket has already been used.");

    public static Error AlreadyCancelled =>
        Error.Conflict(
            "Ticket.AlreadyCancelled",
            "The ticket has already been cancelled.");

    public static Error AlreadyRefunded =>
        Error.Conflict(
            "Ticket.AlreadyRefunded",
            "The ticket has already been refunded.");

    public static Error CannotUse =>
        Error.Conflict(
            "Ticket.CannotUse",
            "This ticket cannot be used.");

    public static Error CannotCancel =>
        Error.Conflict(
            "Ticket.CannotCancel",
            "This ticket cannot be cancelled.");

    public static Error CannotRefund =>
        Error.Conflict(
            "Ticket.CannotRefund",
            "Only a cancelled ticket can be marked as refunded.");
    public static Error AlreadyExpired =>
    Error.Conflict(
        "Ticket.AlreadyExpired",
        "The ticket has already expired.");

    public static Error CannotExpire =>
        Error.Conflict(
            "Ticket.CannotExpire",
            "This ticket cannot be expired in its current state.");
}