using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls.Seats;

public static class SeatErrors
{
    public static readonly Error CategoryRequired =
        Error.Validation(
            "Seat.CategoryRequired",
            "A valid seat category ID is required.");

    public static readonly Error CodeRequired =
        Error.Validation(
            "Seat.CodeRequired",
            "Seat code is required.");

    public static readonly Error AlreadyInactive =
        Error.Conflict(
            "Seat.AlreadyInactive",
            "The seat is already inactive.");

    public static readonly Error AlreadyActive =
        Error.Conflict(
            "Seat.AlreadyActive",
            "The seat is already active.");
}
