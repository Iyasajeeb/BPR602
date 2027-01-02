using MediatR;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Application.Identity.LogoutUser;

public sealed class LogoutUserCommandHandler(
    IUserSessionRepository userSessionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LogoutUserCommand, Result>
{
    public async Task<Result> Handle(
        LogoutUserCommand request,
        CancellationToken cancellationToken)
    {
        var session = await userSessionRepository.GetByIdAsync(
            request.SessionId,
            cancellationToken);

        if (session is null || session.UserId != request.UserId)
            return Result.Success();

        if (session.IsRevoked)
            return Result.Success();

        var revokeResult = session.Revoke(DateTimeOffset.UtcNow);

        if (revokeResult.IsFailure)
            return revokeResult;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}