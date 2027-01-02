using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.Errors;

public static class RefreshTokenErrors
{
    public static readonly Error InvalidRefreshToken =
        Error.Unauthorized(
            "Identity.InvalidRefreshToken",
            "The refresh token is invalid or expired.");
}