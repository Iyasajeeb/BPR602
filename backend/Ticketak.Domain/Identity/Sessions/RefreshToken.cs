
using Ticketak.Domain.Common.Abstractions;

namespace Ticketak.Domain.Identity.Sessions;

public sealed class RefreshToken : Entity
{
    public string TokenHash { get; private set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset ExpiresAtUtc { get; private set; }

    public DateTimeOffset? RevokedAtUtc { get; private set; }

    public Guid? ReplacedByTokenId { get; private set; }

    public bool IsRevoked => RevokedAtUtc.HasValue;

    private RefreshToken()
    {
        // For EF Core
    }

    private RefreshToken(
        string tokenHash,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc)
    {
        TokenHash = tokenHash;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    internal static RefreshToken Create(
        string tokenHash,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc)
    {
        return new RefreshToken(
            tokenHash,
            createdAtUtc,
            expiresAtUtc);
    }

    internal bool IsValidAt(DateTimeOffset utcNow)
    {
        return !IsRevoked && ExpiresAtUtc > utcNow;
    }

    internal void Revoke(
        DateTimeOffset revokedAtUtc,
        Guid? replacedByTokenId = null)
    {
        if (IsRevoked)
            return;

        RevokedAtUtc = revokedAtUtc.ToUniversalTime();
        ReplacedByTokenId = replacedByTokenId;
    }
}
