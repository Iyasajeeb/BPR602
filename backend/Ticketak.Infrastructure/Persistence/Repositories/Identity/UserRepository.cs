
using Microsoft.EntityFrameworkCore;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Identity;

namespace Ticketak.Infrastructure.Persistence.Repositories.Identity;

public sealed class UserRepository(
    ApplicationDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Set<User>()
            .SingleOrDefaultAsync(
                user => user.Id == userId,
                cancellationToken);
    }

    public Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return dbContext.Set<User>()
            .SingleOrDefaultAsync(
                user => user.Email == normalizedEmail,
                cancellationToken);
    }

    public Task<User?> GetByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken = default)
    {
        var normalizedPhoneNumber = phoneNumber.Trim();

        return dbContext.Set<User>()
            .SingleOrDefaultAsync(
                user => user.PhoneNumber == normalizedPhoneNumber,
                cancellationToken);
    }

    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Set<User>()
            .AddAsync(user, cancellationToken);
    }
}
