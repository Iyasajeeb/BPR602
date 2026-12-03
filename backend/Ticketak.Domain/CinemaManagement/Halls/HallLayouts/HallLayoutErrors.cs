using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls.HallLayouts;

public static class HallLayoutErrors
{
    public static readonly Error InvalidDimensions =
        Error.Validation(
            "HallLayout.InvalidDimensions",
            "Rows and columns must be greater than zero.");

    public static readonly Error LayoutLocked =
        Error.Conflict(
            "HallLayout.Locked",
            "A locked layout cannot be modified.");

    public static readonly Error SeatAlreadyAssigned =
        Error.Conflict(
            "HallLayout.SeatAlreadyAssigned",
            "This seat is already assigned to the layout.");

    public static readonly Error PositionAlreadyOccupied =
        Error.Conflict(
            "HallLayout.PositionAlreadyOccupied",
            "This position is already occupied.");

    public static readonly Error InvalidSeatPosition =
        Error.Validation(
            "HallLayout.InvalidSeatPosition",
            "The seat position is outside the layout dimensions.");

    public static readonly Error SeatNotFound =
        Error.NotFound(
            "HallLayout.SeatNotFound",
            "The requested seat was not found in this layout.");

    public static readonly Error AlreadyLocked =
        Error.Conflict(
            "HallLayout.AlreadyLocked",
            "The layout is already locked.");
   
}