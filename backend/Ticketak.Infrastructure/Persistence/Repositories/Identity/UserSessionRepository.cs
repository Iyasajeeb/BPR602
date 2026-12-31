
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
}
