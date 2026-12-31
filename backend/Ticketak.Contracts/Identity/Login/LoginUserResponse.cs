namespace Ticketak.Contracts.Identity.Login;

public sealed record LoginUserResponse(
    Guid UserId,
    Guid SessionId,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    string TokenType,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);