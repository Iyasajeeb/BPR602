using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Abstractions.Authentication;

public interface IIdentityService
{
    Task<Result> CreateUserAsync(
        Guid userId,
        string? email,
        string? phoneNumber,
        string password,
        CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default);
}