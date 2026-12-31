using Ticketak.Domain.Identity;

namespace Ticketak.Application.Abstractions.Authentication;

public interface ITokenService
{
    GeneratedAccessToken CreateAccessToken(
        User user,
        Guid sessionId,
        DateTimeOffset issuedAtUtc,
        DateTimeOffset sessionExpiresAtUtc);

    string GenerateRefreshToken();

    string HashRefreshToken(string refreshToken);

    DateTimeOffset GetRefreshTokenExpiration(
        DateTimeOffset issuedAtUtc);
}

public sealed record GeneratedAccessToken(
    string Value,
    DateTimeOffset ExpiresAtUtc);