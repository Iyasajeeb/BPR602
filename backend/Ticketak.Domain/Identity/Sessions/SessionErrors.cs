
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Identity.Sessions;

public static class SessionErrors
{
    public static readonly Error UserIdRequired =
        Error.Validation(
            "Session.UserIdRequired",
            "A valid user ID is required.");

    public static readonly Error InvalidExpiration =
        Error.Validation(
            "Session.InvalidExpiration",
            "Expiration time must be later than creation time.");

    public static readonly Error SessionExpired =
        Error.Conflict(
            "Session.Expired",
            "The session has expired.");

    public static readonly Error SessionRevoked =
        Error.Conflict(
            "Session.Revoked",
            "The session has been revoked.");

    public static readonly Error InvalidTokenHash =
        Error.Validation(
            "Session.InvalidTokenHash",
            "A valid refresh token hash is required.");

    public static readonly Error RefreshTokenNotFound =
        Error.NotFound(
            "Session.RefreshTokenNotFound",
            "The refresh token was not found in this session.");

    public static readonly Error RefreshTokenExpired =
        Error.Conflict(
            "Session.RefreshTokenExpired",
            "The refresh token has expired.");

    public static readonly Error RefreshTokenReuseDetected =
        Error.Conflict(
            "Session.RefreshTokenReuseDetected",
            "A revoked refresh token was reused. The session has been revoked.");

    public static readonly Error DuplicateRefreshToken =
        Error.Conflict(
            "Session.DuplicateRefreshToken",
            "This refresh token already exists in the session.");
    public static readonly Error ActiveRefreshTokenAlreadyExists =
    Error.Conflict(
        "Session.ActiveRefreshTokenAlreadyExists",
        "This session already has an active refresh token.");
}
