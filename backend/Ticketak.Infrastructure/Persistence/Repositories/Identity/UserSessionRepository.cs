
using Microsoft.EntityFrameworkCore;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Identity.Sessions;

namespace Ticketak.Infrastructure.Persistence.Repositories.Identity;

public sealed class UserSessionRepository(
    ApplicationDbContext dbContext) : IUserSessionRepository
{
    public Task<UserSession?> GetByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Set<UserSession>()
            .Include(session => session.RefreshTokens)
            .SingleOrDefaultAsync(
                session => session.Id == sessionId,
                cancellationToken);
    }

    public Task<UserSession?> GetByRefreshTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        var normalizedHash = tokenHash.Trim();

        return dbContext.Set<UserSession>()
            .Include(session => session.RefreshTokens)
            .SingleOrDefaultAsync(
                session => session.RefreshTokens.Any(
                    token => token.TokenHash == normalizedHash),
                cancellationToken);
    }

    public async Task AddAsync(
        UserSession session,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);

        await dbContext.Set<UserSession>()
            .AddAsync(session, cancellationToken);
    }

    public async Task<UserSession?> GetByRefreshTokenHashForUpdateAsync(
      string tokenHash,
      CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

        var normalizedHash = tokenHash.Trim();

        var sessionId = await dbContext.Set<UserSession>()
            .Where(session => session.RefreshTokens.Any(
                token => token.TokenHash == normalizedHash))
            .Select(session => session.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (sessionId == Guid.Empty)
            return null;

        return await dbContext.Set<UserSession>()
            .FromSqlInterpolated(
                $"SELECT * FROM user_sessions WHERE \"Id\" = {sessionId} FOR UPDATE")
            .Include(session => session.RefreshTokens)
            .SingleOrDefaultAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<UserSession>> GetByUserIdAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Set<UserSession>()
            .Include(session => session.RefreshTokens)
            .Where(session => session.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}
