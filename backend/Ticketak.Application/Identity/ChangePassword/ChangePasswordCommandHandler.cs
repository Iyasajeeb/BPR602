using MediatR;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IIdentityService identityService,
    IUserSessionRepository sessionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(
        ChangePasswordCommand request,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        var passwordResult = await identityService.ChangePasswordAsync(
            request.UserId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);

        if (passwordResult.IsFailure)
        {
            await transaction.RollbackAsync(cancellationToken);
            return passwordResult;
        }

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