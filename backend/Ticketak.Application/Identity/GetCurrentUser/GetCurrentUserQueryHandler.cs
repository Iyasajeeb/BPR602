using MediatR;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;

namespace Ticketak.Application.Identity.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(
    IUserRepository userRepository)
    : IRequestHandler<
        GetCurrentUserQuery,
        Result<GetCurrentUserResult>>
{
    public async Task<Result<GetCurrentUserResult>> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            request.UserId,
            cancellationToken);

        if (user is null)
        {
            return Result<GetCurrentUserResult>
                        .Failure(UserErrors.NotFound);
        }

        var result = new GetCurrentUserResult(
            user.Id,
            user.DisplayName,
            user.Email,
            user.PhoneNumber,
            user.AccountStatus.ToString(),
            user.EmailVerifiedAt,
            user.PhoneVerifiedAt);

        return Result<GetCurrentUserResult>.Success(result);
    }
}