
namespace Ticketak.Application.Identity.RefreshToken
{
    public sealed record RefreshTokenResult(
    Guid UserId,
    Guid SessionId,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);
}
