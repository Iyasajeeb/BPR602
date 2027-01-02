
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Identity.Sessions;

public sealed class UserSession : AggregateRoot
{
    private readonly List<RefreshToken> _refreshTokens = [];

    public Guid UserId { get; private set; }

    public string? DeviceName { get; private set; }

    public string? UserAgent { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset LastActivityAtUtc { get; private set; }

    public DateTimeOffset ExpiresAtUtc { get; private set; }

    public DateTimeOffset? RevokedAtUtc { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens =>
        _refreshTokens.AsReadOnly();

    public bool IsRevoked => RevokedAtUtc.HasValue;

    private UserSession()
    {
        // For EF Core
    }

    private UserSession(
        Guid userId,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc)
    {
        UserId = userId;
        DeviceName = deviceName;
        UserAgent = userAgent;
        IpAddress = ipAddress;
        CreatedAtUtc = createdAtUtc;
        LastActivityAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public static Result<UserSession> Create(
        Guid userId,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc)
    {
        if (userId == Guid.Empty)
        {
            return Result<UserSession>.Failure(
                SessionErrors.UserIdRequired);
        }

        createdAtUtc = createdAtUtc.ToUniversalTime();
        expiresAtUtc = expiresAtUtc.ToUniversalTime();

        if (expiresAtUtc <= createdAtUtc)
        {
            return Result<UserSession>.Failure(
                SessionErrors.InvalidExpiration);
        }

        if (createdAtUtc == default || expiresAtUtc == default)
        {
            return Result<UserSession>.Failure(
                SessionErrors.InvalidExpiration);
        }
        var session = new UserSession(
            userId,
            Normalize(deviceName),
            Normalize(userAgent),
            Normalize(ipAddress),
            createdAtUtc,
            expiresAtUtc);

        return Result<UserSession>.Success(session);
    }

    public Result<RefreshToken> IssueRefreshToken(
        string tokenHash,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset issuedAtUtc)
    {
        issuedAtUtc = issuedAtUtc.ToUniversalTime();
        expiresAtUtc = expiresAtUtc.ToUniversalTime();

        tokenHash = tokenHash?.Trim() ?? string.Empty;

        var validation = ValidateTokenIssuance(
            tokenHash,
            expiresAtUtc,
            issuedAtUtc);

        if (validation.IsFailure)
            return Result<RefreshToken>.Failure(validation.Errors);

        if (_refreshTokens.Any(token =>
            !token.IsRevoked &&
            token.ExpiresAtUtc > issuedAtUtc))
        {
            return Result<RefreshToken>.Failure(
                SessionErrors.ActiveRefreshTokenAlreadyExists);
        }

        var token = RefreshToken.Create(
            tokenHash,
            issuedAtUtc,
            expiresAtUtc);

        _refreshTokens.Add(token);

        return Result<RefreshToken>.Success(token);
    }

    public Result<RefreshToken> RotateRefreshToken(
        string currentTokenHash,
        string newTokenHash,
        DateTimeOffset newTokenExpiresAtUtc,
        DateTimeOffset rotatedAtUtc)
    {
        rotatedAtUtc = rotatedAtUtc.ToUniversalTime();
        newTokenExpiresAtUtc = newTokenExpiresAtUtc.ToUniversalTime();

        if (IsRevoked)
        {
            return Result<RefreshToken>.Failure(
                SessionErrors.SessionRevoked);
        }

        if (ExpiresAtUtc <= rotatedAtUtc)
        {
            return Result<RefreshToken>.Failure(
                SessionErrors.SessionExpired);
        }

        currentTokenHash = currentTokenHash?.Trim() ?? string.Empty;
        newTokenHash = newTokenHash?.Trim() ?? string.Empty;

        var validation = ValidateTokenIssuance(
            newTokenHash,
            newTokenExpiresAtUtc,
            rotatedAtUtc);

        if (validation.IsFailure)
            return Result<RefreshToken>.Failure(validation.Errors);

        if (string.IsNullOrWhiteSpace(currentTokenHash))
        {
            return Result<RefreshToken>.Failure(
                SessionErrors.InvalidTokenHash);
        }

        var currentToken = _refreshTokens
            .SingleOrDefault(x => x.TokenHash == currentTokenHash);

        if (currentToken is null)
        {
            return Result<RefreshToken>.Failure(
                SessionErrors.RefreshTokenNotFound);
        }

        // Reusing an already revoked token is a security incident.
        if (currentToken.IsRevoked)
        {
            Revoke(rotatedAtUtc);

            return Result<RefreshToken>.Failure(
                SessionErrors.RefreshTokenReuseDetected);
        }

        if (!currentToken.IsValidAt(rotatedAtUtc))
        {
            return Result<RefreshToken>.Failure(
                SessionErrors.RefreshTokenExpired);
        }

        var newToken = RefreshToken.Create(
            newTokenHash,
            rotatedAtUtc,
            newTokenExpiresAtUtc);

        // Validate first, then mutate the aggregate.
        currentToken.Revoke(
            rotatedAtUtc,
            newToken.Id);

        _refreshTokens.Add(newToken);

        LastActivityAtUtc = rotatedAtUtc;

        return Result<RefreshToken>.Success(newToken);
    }

    public Result Revoke(DateTimeOffset revokedAtUtc)
    {
        if (IsRevoked)
            return Result.Failure(SessionErrors.SessionRevoked);

        revokedAtUtc = revokedAtUtc.ToUniversalTime();

        RevokedAtUtc = revokedAtUtc;

        foreach (var token in _refreshTokens)
        {
            token.Revoke(revokedAtUtc);
        }

        return Result.Success();
    }

    public Result UpdateLastActivity(DateTimeOffset activityAtUtc)
    {
        activityAtUtc = activityAtUtc.ToUniversalTime();

        if (IsRevoked)
        {
            return Result.Failure(
                SessionErrors.SessionRevoked);
        }

        if (ExpiresAtUtc <= activityAtUtc)
        {
            return Result.Failure(
                SessionErrors.SessionExpired);
        }

        if (activityAtUtc < LastActivityAtUtc)
        {
            return Result.Failure(
                SessionErrors.InvalidExpiration);
        }

        LastActivityAtUtc = activityAtUtc;

        return Result.Success();
    }

    private Result ValidateTokenIssuance(
        string tokenHash,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset issuedAtUtc)
    {
        if (IsRevoked)
        {
            return Result.Failure(
                SessionErrors.SessionRevoked);
        }

        if (ExpiresAtUtc <= issuedAtUtc)
        {
            return Result.Failure(
                SessionErrors.SessionExpired);
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            return Result.Failure(
                SessionErrors.InvalidTokenHash);
        }

        tokenHash = tokenHash.Trim();

        if (_refreshTokens.Any(x => x.TokenHash == tokenHash))
        {
            return Result.Failure(
                SessionErrors.DuplicateRefreshToken);
        }

        if (expiresAtUtc <= issuedAtUtc ||
            expiresAtUtc > ExpiresAtUtc)
        {
            return Result.Failure(
                SessionErrors.InvalidExpiration);
        }

        return Result.Success();
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
