namespace Ticketak.Application.Identity.Commands.LoginUser;

public sealed record LoginUserResult(
    Guid UserId,
    Guid SessionId,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);