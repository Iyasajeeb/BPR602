using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.HallFeatures;

public static class HallFeatureErrors
{
    public static Error NameRequired => Error.Validation(
        "HallFeature.NameRequired",
        "Hall feature name is required.");

    public static Error AlreadyInactive => Error.Conflict(
        "HallFeature.AlreadyInactive",
        "Hall feature is already inactive.");

    public static Error AlreadyActive => Error.Conflict(
        "HallFeature.AlreadyActive",
        "Hall feature is already active.");

    public static Error CannotModifyInactive => Error.Conflict(
        "HallFeature.CannotModifyInactive",
        "An inactive hall feature cannot be modified.");
}