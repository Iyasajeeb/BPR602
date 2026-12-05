
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Booking.SeatHold;

public static class SeatHoldErrors
{
    public static readonly Error UserRequired =
        Error.Validation(
            "SeatHold.UserRequired",
            "User ID is required.");

    public static readonly Error ScreeningRequired =
        Error.Validation(
            "SeatHold.ScreeningRequired",
            "Screening ID is required.");

    public static readonly Error SeatRequired =
        Error.Validation(
            "SeatHold.SeatRequired",
            "Seat ID is required.");

    public static readonly Error NoSeatsProvided =
        Error.Validation(
            "SeatHold.NoSeatsProvided",
            "At least one seat must be included in a seat hold.");

    public static readonly Error DuplicateSeat =
        Error.Conflict(
            "SeatHold.DuplicateSeat",
            "The seat is already included in this seat hold.");

    public static readonly Error SeatNotFound =
        Error.NotFound(
            "SeatHold.SeatNotFound",
            "The seat does not exist in this seat hold.");

    public static readonly Error CannotRemoveLastSeat =
        Error.Conflict(
            "SeatHold.CannotRemoveLastSeat",
            "A seat hold must contain at least one seat.");

    public static readonly Error InvalidExpiration =
        Error.Validation(
            "SeatHold.InvalidExpiration",
            "Expiration time must be later than creation time.");

    public static readonly Error InvalidTimestamp =
        Error.Validation(
            "SeatHold.InvalidTimestamp",
            "The supplied timestamp is invalid.");

    public static readonly Error AlreadyConfirmed =
        Error.Conflict(
            "SeatHold.AlreadyConfirmed",
            "The seat hold has already been confirmed.");

    public static readonly Error AlreadyReleased =
        Error.Conflict(
            "SeatHold.AlreadyReleased",
            "The seat hold has already been released.");

    public static readonly Error AlreadyExpired =
        Error.Conflict(
            "SeatHold.AlreadyExpired",
            "The seat hold has already expired.");

    public static readonly Error HoldExpired =
        Error.Conflict(
            "SeatHold.HoldExpired",
            "The seat hold has expired.");

    public static readonly Error HoldNotExpired =
        Error.Conflict(
            "SeatHold.HoldNotExpired",
            "The seat hold expiration time has not been reached.");

    public static readonly Error CannotModify =
        Error.Conflict(
            "SeatHold.CannotModify",
            "The seat hold cannot be modified in its current state.");

    public static readonly Error CannotConfirm =
        Error.Conflict(
            "SeatHold.CannotConfirm",
            "The seat hold cannot be confirmed in its current state.");

    public static readonly Error CannotRelease =
        Error.Conflict(
            "SeatHold.CannotRelease",
            "The seat hold cannot be released in its current state.");
}
