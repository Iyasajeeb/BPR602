using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Domain.Identity;
using Ticketak.Infrastructure.Identity.Modules;

namespace Ticketak.Infrastructure.Identity;

public sealed class JwtTokenService(
    IOptions<JwtOptions> options) : ITokenService
{
    private readonly JwtOptions _options = options.Value;

    public GeneratedAccessToken CreateAccessToken(
        User user,
        Guid sessionId,
        DateTimeOffset issuedAtUtc,
        DateTimeOffset sessionExpiresAtUtc)
    {
        ArgumentNullException.ThrowIfNull(user);

        var expiresAtUtc = issuedAtUtc.AddMinutes(
            _options.AccessTokenExpirationMinutes);

        // Access token cannot outlive its session.
        if (expiresAtUtc > sessionExpiresAtUtc)
            expiresAtUtc = sessionExpiresAtUtc;

        if (expiresAtUtc <= issuedAtUtc)
        {
            throw new InvalidOperationException(
                "The session has no remaining lifetime.");
        }

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("sid", sessionId.ToString()),
            new("name", user.DisplayName)
        };

        if (user.Email is not null)
        {
            claims.Add(
                new Claim(
                    JwtRegisteredClaimNames.Email,
                    user.Email));
        }

        if (user.PhoneNumber is not null)
        {
            claims.Add(
                new Claim(
                    "phone_number",
                    user.PhoneNumber));
        }

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SigningKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: issuedAtUtc.UtcDateTime,
            expires: expiresAtUtc.UtcDateTime,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        return new GeneratedAccessToken(
            token,
            expiresAtUtc);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Base64UrlEncoder.Encode(randomBytes);
    }

    public string HashRefreshToken(string refreshToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

        var bytes = Encoding.UTF8.GetBytes(refreshToken);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }

    public DateTimeOffset GetRefreshTokenExpiration(
        DateTimeOffset issuedAtUtc)
    {
        return issuedAtUtc.AddDays(
            _options.RefreshTokenExpirationDays);
    }
}