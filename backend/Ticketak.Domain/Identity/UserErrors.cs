
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Identity;

public static class UserErrors
{
    public static readonly Error DisplayNameRequired =
        Error.Validation(
            "User.DisplayNameRequired",
            "Display name is required.");

    public static readonly Error ContactInformationRequired =
        Error.Validation(
            "User.ContactInformationRequired",
            "At least an email address or phone number is required.");

    public static readonly Error EmailNotAvailable =
        Error.Validation(
            "User.EmailNotAvailable",
            "This user does not have an email address.");

    public static readonly Error EmailAlreadyInUse =
        Error.Conflict(
            "User.EmailAlreadyInUse",
            "This email address is already in use.");
    public static readonly Error PhoneNumberNotAvailable =
        Error.Validation(
            "User.PhoneNumberNotAvailable",
            "This user does not have a phone number.");

    public static readonly Error PhoneNumberAlreadyInUse =
        Error.Conflict(
            "User.PhoneNumberAlreadyInUse",
            "This phone number is already in use.");
    public static readonly Error AlreadySuspended =
        Error.Conflict(
            "User.AlreadySuspended",
            "The user account is already suspended.");

    public static readonly Error CannotReactivate =
        Error.Conflict(
            "User.CannotReactivate",
            "Only suspended accounts can be reactivated.");

    public static readonly Error AlreadyDeactivated =
        Error.Conflict(
            "User.AlreadyDeactivated",
            "The user account is already deactivated.");
    public static readonly Error NotFound =
        Error.NotFound(
            "User.NotFound",
            "The user account was not found.");
}
