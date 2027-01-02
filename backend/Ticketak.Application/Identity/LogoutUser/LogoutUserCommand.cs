using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.LogoutUser;

public sealed record LogoutUserCommand(
    Guid UserId,
    Guid SessionId)
    : IRequest<Result>;