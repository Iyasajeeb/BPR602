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
    Task<Result> UpdateUserContactInformationAsync(
    Guid userId,
    string? email,
    string? phoneNumber,
    CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);
}