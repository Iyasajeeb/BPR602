using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.UpdateProfile;

public sealed record UpdateProfileCommand(
    Guid UserId,
    string DisplayName,
    string? Email,
    string? PhoneNumber)
    : IRequest<Result<UpdateProfileResult>>;