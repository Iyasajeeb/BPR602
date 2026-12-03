using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.CinemaManagement.Staff;

public static class CinemaStaffErrors
{
    public static readonly Error CinemaRequired =
        Error.Validation(
            "CinemaStaff.CinemaRequired",
            "A valid cinema ID is required.");

    public static readonly Error UserRequired =
        Error.Validation(
            "CinemaStaff.UserRequired",
            "A valid user ID is required.");

    public static readonly Error InvalidRole =
        Error.Validation(
            "CinemaStaff.InvalidRole",
            "The selected staff role is invalid.");

    public static readonly Error AlreadyAssigned =
        Error.Conflict(
            "CinemaStaff.AlreadyAssigned",
            "This user already has an active assignment in this cinema.");

    public static readonly Error AssignmentNotFound =
        Error.NotFound(
            "CinemaStaff.AssignmentNotFound",
            "The staff assignment was not found.");

    public static readonly Error AssignmentAlreadyRevoked =
        Error.Conflict(
            "CinemaStaff.AssignmentAlreadyRevoked",
            "This staff assignment has already been revoked.");
    public static readonly Error InvalidTimestamp =
    Error.Validation(
        "CinemaStaff.InvalidTimestamp",
        "The supplied timestamp is invalid.");
}