
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Cinema;

public static class CinemaErrors
{
    public static readonly Error AreaRequired =
        Error.Validation(
            "Cinema.AreaRequired",
            "A valid area ID is required.");

    public static readonly Error NameRequired =
        Error.Validation(
            "Cinema.NameRequired",
            "Cinema name is required.");

    public static readonly Error AddressRequired =
        Error.Validation(
            "Cinema.AddressRequired",
            "Cinema address is required.");

    public static readonly Error TimeZoneRequired =
        Error.Validation(
            "Cinema.TimeZoneRequired",
            "Cinema time zone is required.");

    public static readonly Error InvalidCoordinates =
        Error.Validation(
            "Cinema.InvalidCoordinates",
            "Latitude and longitude must both be provided and within valid ranges.");

    public static readonly Error AlreadyInactive =
        Error.Conflict(
            "Cinema.AlreadyInactive",
            "The cinema is already inactive.");

    public static readonly Error AlreadyActive =
        Error.Conflict(
            "Cinema.AlreadyActive",
            "The cinema is already active.");
    public static readonly Error InvalidOperatingHours =
    Error.Validation(
        "Cinema.InvalidOperatingHours",
        "The operating hours are invalid.");

    public static readonly Error OperatingHoursAlreadyExist =
        Error.Conflict(
            "Cinema.OperatingHoursAlreadyExist",
            "Operating hours already exist for this day.");

    public static readonly Error OperatingHoursNotFound =
        Error.NotFound(
            "Cinema.OperatingHoursNotFound",
            "Operating hours for the requested day were not found.");

    public static readonly Error OperatingExceptionAlreadyExists =
        Error.Conflict(
            "Cinema.OperatingExceptionAlreadyExists",
            "An operating exception already exists for this date.");

    public static readonly Error OperatingExceptionNotFound =
        Error.NotFound(
            "Cinema.OperatingExceptionNotFound",
            "The operating exception was not found.");

    public static readonly Error AmenityNameRequired =
    Error.Validation(
        "Cinema.AmenityNameRequired",
        "Amenity name is required.");

    public static readonly Error AmenityAlreadyExists =
        Error.Conflict(
            "Cinema.AmenityAlreadyExists",
            "This amenity already exists for the cinema.");

    public static readonly Error AmenityNotFound =
        Error.NotFound(
            "Cinema.AmenityNotFound",
            "The requested amenity was not found.");
}
