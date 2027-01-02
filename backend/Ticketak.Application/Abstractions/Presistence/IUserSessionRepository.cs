using Ticketak.Domain.Identity.Sessions;

namespace Ticketak.Application.Abstractions.Persistence;

public interface IUserSessionRepository
{
    Task<UserSession?> GetByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task<UserSession?> GetByRefreshTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task<UserSession?> GetByRefreshTokenHashForUpdateAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        UserSession session,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserSession>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}