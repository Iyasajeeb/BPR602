using MediatR;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Application.Identity.Errors;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;
using Ticketak.Domain.Identity.Sessions;

namespace Ticketak.Application.Identity.RefreshToken;

public sealed class RefreshTokenCommandHandler(
    IUserSessionRepository userSessionRepository,
    IUserRepository userRepository,
    ITokenService tokenService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<
        RefreshTokenCommand,
        Result<RefreshTokenResult>>
{
    public async Task<Result<RefreshTokenResult>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Result<RefreshTokenResult>.Failure(
                RefreshTokenErrors.InvalidRefreshToken);
        }

        var now = DateTimeOffset.UtcNow;

        var currentTokenHash = tokenService.HashRefreshToken(
            request.RefreshToken);

        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        // This query locks the session row until the transaction completes.
        var session =
            await userSessionRepository.GetByRefreshTokenHashForUpdateAsync(
                currentTokenHash,
                cancellationToken);

        if (session is null)
        {
            return Result<RefreshTokenResult>.Failure(
                RefreshTokenErrors.InvalidRefreshToken);
        }

        var user = await userRepository.GetByIdAsync(
            session.UserId,
            cancellationToken);

        if (user is null || user.AccountStatus != UserAccountStatus.Active)
        {
            return Result<RefreshTokenResult>.Failure(
                RefreshTokenErrors.InvalidRefreshToken);
        }

        var newRefreshToken = tokenService.GenerateRefreshToken();

        var newRefreshTokenHash = tokenService.HashRefreshToken(
            newRefreshToken);

        var configuredExpiration =
            tokenService.GetRefreshTokenExpiration(now);

        // A refresh token must never outlive its session.
        var newRefreshTokenExpiration =
            configuredExpiration < session.ExpiresAtUtc
                ? configuredExpiration
                : session.ExpiresAtUtc;

        var rotationResult = session.RotateRefreshToken(
            currentTokenHash,
            newRefreshTokenHash,
            newRefreshTokenExpiration,
            now);

        if (rotationResult.IsFailure)
        {
            // Reuse detection revokes the session inside the Domain.
            // Persist that security action instead of rolling it back.
            if (rotationResult.Errors.Any(
                error => error.Code ==
                    SessionErrors.RefreshTokenReuseDetected.Code))
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }

            return Result<RefreshTokenResult>.Failure(
                RefreshTokenErrors.InvalidRefreshToken);
        }

        var accessToken = tokenService.CreateAccessToken(
            user,
            session.Id,
            now,
            session.ExpiresAtUtc);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<RefreshTokenResult>.Success(
            new RefreshTokenResult(
                user.Id,
                session.Id,
                accessToken.Value,
                accessToken.ExpiresAtUtc,
                newRefreshToken,
                newRefreshTokenExpiration));
    }
}