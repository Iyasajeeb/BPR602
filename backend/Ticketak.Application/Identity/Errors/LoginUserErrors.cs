using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.Commands.LoginUser.Errors;

public static class LoginUserErrors
{
    public static readonly Error InvalidCredentials =
        Error.Unauthorized(
            "Identity.InvalidCredentials",
            "The provided credentials are invalid.");

    public static readonly Error AccountInactive =
        Error.Forbidden(
            "Identity.AccountInactive",
            "This account is not active.");
}