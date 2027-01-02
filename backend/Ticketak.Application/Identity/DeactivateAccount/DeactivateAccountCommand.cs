using MediatR;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.DeactivateAccount;

public sealed record DeactivateAccountCommand(Guid UserId)
    : IRequest<Result>;