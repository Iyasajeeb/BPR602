using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Pricing;

public static class CinemaTicketPriceErrors
{
    public static Error CinemaRequired => Error.Validation(
        "CinemaTicketPrice.CinemaRequired",
        "Cinema is required.");

    public static Error SeatCategoryRequired => Error.Validation(
        "CinemaTicketPrice.SeatCategoryRequired",
        "Seat category is required.");

    public static Error InvalidPrice => Error.Validation(
        "CinemaTicketPrice.InvalidPrice",
        "Ticket price must be greater than zero.");

    public static Error AlreadyInactive => Error.Conflict(
        "CinemaTicketPrice.AlreadyInactive",
        "Ticket price is already inactive.");

    public static Error AlreadyActive => Error.Conflict(
        "CinemaTicketPrice.AlreadyActive",
        "Ticket price is already active.");

    public static Error CannotModifyInactive => Error.Conflict(
        "CinemaTicketPrice.CannotModifyInactive",
        "An inactive ticket price cannot be modified.");
}