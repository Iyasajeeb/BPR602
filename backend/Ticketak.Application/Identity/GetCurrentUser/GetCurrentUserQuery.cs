using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId)
    : IRequest<Result<GetCurrentUserResult>>;