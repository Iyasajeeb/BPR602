using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls.Templates;

public static class HallLayoutTemplateErrors
{
    public static Error NameRequired => Error.Validation(
        "HallLayoutTemplate.NameRequired",
        "Template name is required.");

    public static Error InvalidDimensions => Error.Validation(
        "HallLayoutTemplate.InvalidDimensions",
        "Rows and columns must be greater than zero.");

    public static Error AlreadyInactive => Error.Conflict(
        "HallLayoutTemplate.AlreadyInactive",
        "Template is already inactive.");

    public static Error AlreadyActive => Error.Conflict(
        "HallLayoutTemplate.AlreadyActive",
        "Template is already active.");

    public static Error CannotModifyInactive => Error.Conflict(
        "HallLayoutTemplate.CannotModifyInactive",
        "An inactive template cannot be modified.");

    public static Error InvalidSeatPosition => Error.Validation(
        "HallLayoutTemplate.InvalidSeatPosition",
        "The supplied seat position is invalid.");

    public static Error PositionAlreadyOccupied => Error.Conflict(
        "HallLayoutTemplate.PositionAlreadyOccupied",
        "Another seat already occupies this position.");

    public static Error SeatPositionNotFound => Error.NotFound(
        "HallLayoutTemplate.SeatPositionNotFound",
        "The requested seat position was not found.");

    public static Error CannotReduceDimensions => Error.Conflict(
        "HallLayoutTemplate.CannotReduceDimensions",
        "Dimensions cannot be reduced while they contain seat positions.");
}