
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Halls;

public static class HallErrors
{
    public static readonly Error CinemaRequired =
        Error.Validation(
            "Hall.CinemaRequired",
            "A valid cinema ID is required.");

    public static readonly Error NameRequired =
        Error.Validation(
            "Hall.NameRequired",
            "Hall name is required.");

    public static readonly Error AlreadyInactive =
        Error.Conflict(
            "Hall.AlreadyInactive",
            "The hall is already inactive.");

    public static readonly Error AlreadyActive =
        Error.Conflict(
            "Hall.AlreadyActive",
            "The hall is already active.");

    public static readonly Error HallInactive =
        Error.Conflict(
            "Hall.Inactive",
            "Seats cannot be added to an inactive hall.");

    public static readonly Error SeatAlreadyExists =
        Error.Conflict(
            "Hall.SeatAlreadyExists",
            "A seat with this code already exists in the hall.");

    public static readonly Error SeatNotFound =
        Error.NotFound(
            "Hall.SeatNotFound",
            "The requested seat does not exist in this hall.");
    public static readonly Error LayoutAlreadyExists =
   Error.Conflict(
       "Hall.LayoutAlreadyExists",
       "An initial layout has already been created for this hall.");

    public static readonly Error LayoutNotFound =
        Error.NotFound(
            "Hall.LayoutNotFound",
            "The requested layout does not exist in this hall.");

    public static readonly Error NoCurrentLayout =
        Error.NotFound(
            "Hall.NoCurrentLayout",
            "The hall does not have a current layout.");

    public static readonly Error HallMustBeActive =
        Error.Conflict(
            "Hall.MustBeActive",
            "A layout cannot be created for an inactive hall.");
    public static readonly Error SeatInactive =
    Error.Conflict(
        "Hall.SeatInactive",
        "An inactive seat cannot be added to a layout.");
    public static Error FeatureRequired => Error.Validation(
    "Hall.FeatureRequired",
    "A valid hall feature is required.");

    public static Error FeatureAlreadyAssigned => Error.Conflict(
        "Hall.FeatureAlreadyAssigned",
        "This feature is already assigned to the hall.");

    public static Error FeatureNotAssigned => Error.NotFound(
        "Hall.FeatureNotAssigned",
        "The feature is not assigned to the hall.");

    public static Error InvalidTimestamp => Error.Validation(
        "Hall.InvalidTimestamp",
        "The supplied timestamp is invalid.");
}
