using MediatR;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Application.Identity.Commands.LoginUser.Errors;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;
using Ticketak.Domain.Identity.Sessions;

namespace Ticketak.Application.Identity.Commands.LoginUser;

public sealed class LoginUserCommandHandler(
    IUserRepository userRepository,
    IUserSessionRepository userSessionRepository,
    IIdentityService identityService,
    ITokenService tokenService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LoginUserCommand, Result<LoginUserResult>>
{
    public async Task<Result<LoginUserResult>> Handle(
        LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        var identifier = request.Identifier.Trim();

        User? user;

        if (identifier.Contains('@'))
        {
            user = await userRepository.GetByEmailAsync(
                identifier,
                cancellationToken);
        }
        else
        {
            user = await userRepository.GetByPhoneNumberAsync(
                identifier,
                cancellationToken);
        }

        if (user is null)
        {
            return Result<LoginUserResult>.Failure(
                LoginUserErrors.InvalidCredentials);
        }

        var passwordIsValid = await identityService.CheckPasswordAsync(
            user.Id,
            request.Password,
            cancellationToken);

        if (!passwordIsValid)
        {
            return Result<LoginUserResult>.Failure(
                LoginUserErrors.InvalidCredentials);
        }

        if (user.AccountStatus != UserAccountStatus.Active)
        {
            return Result<LoginUserResult>.Failure(
                LoginUserErrors.AccountInactive);
        }

        var now = DateTimeOffset.UtcNow;

        var refreshTokenExpiresAtUtc =
            tokenService.GetRefreshTokenExpiration(now);

        var sessionResult = UserSession.Create(
            user.Id,
            request.DeviceName,
            request.UserAgent,
            request.IpAddress,
            now,
            refreshTokenExpiresAtUtc);

        if (sessionResult.IsFailure)
        {
            return Result<LoginUserResult>.Failure(
                sessionResult.Errors);
        }

        var session = sessionResult.Value;

        var refreshToken = tokenService.GenerateRefreshToken();

        var refreshTokenHash = tokenService.HashRefreshToken(
            refreshToken);

        var refreshTokenResult = session.IssueRefreshToken(
            refreshTokenHash,
            refreshTokenExpiresAtUtc,
            now);

        if (refreshTokenResult.IsFailure)
        {
            return Result<LoginUserResult>.Failure(
                refreshTokenResult.Errors);
        }

        var accessToken = tokenService.CreateAccessToken(
            user,
            session.Id,
            now,
            session.ExpiresAtUtc);

        await using (var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken))
        {

            await userSessionRepository.AddAsync(
                session,
                cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }


        return Result<LoginUserResult>.Success(
            new LoginUserResult(
                user.Id,
                session.Id,
                user.DisplayName,
                user.Email,
                user.PhoneNumber,
                accessToken.Value,
                accessToken.ExpiresAtUtc,
                refreshToken,
                refreshTokenExpiresAtUtc));
    }
}