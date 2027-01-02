using MediatR;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;

namespace Ticketak.Application.Identity.DeactivateAccount;

public sealed class DeactivateAccountCommandHandler(
    IUserRepository userRepository,
    IUserSessionRepository sessionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeactivateAccountCommand, Result>
{
    public async Task<Result> Handle(
        DeactivateAccountCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            request.UserId,
            cancellationToken);

        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        var deactivateResult = user.Deactivate();

        if (deactivateResult.IsFailure)
            return deactivateResult;

        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        var sessions = await sessionRepository.GetByUserIdAsync(
            request.UserId,
            cancellationToken);

        var now = DateTimeOffset.UtcNow;

        foreach (var session in sessions.Where(x => !x.IsRevoked))
        {
            session.Revoke(now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result.Success();
    }
}