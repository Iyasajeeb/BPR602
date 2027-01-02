using MediatR;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;

namespace Ticketak.Application.Identity.UpdateProfile;

public sealed class UpdateProfileCommandHandler(
    IUserRepository userRepository,
    IIdentityService identityService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProfileCommand, Result<UpdateProfileResult>>
{
    public async Task<Result<UpdateProfileResult>> Handle(
        UpdateProfileCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            request.UserId,
            cancellationToken);

        if (user is null)
        {
            return Result<UpdateProfileResult>.Failure(UserErrors.NotFound);
        }

        var email = string.IsNullOrWhiteSpace(request.Email)
            ? null
            : request.Email.Trim().ToLowerInvariant();

        var phoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
            ? null
            : request.PhoneNumber.Trim();

        if (email is not null)
        {
            var existingEmailUser = await userRepository.GetByEmailAsync(
                email,
                cancellationToken);

            if (existingEmailUser is not null &&
                existingEmailUser.Id != user.Id)
            {
                return Result<UpdateProfileResult>.Failure(UserErrors.EmailAlreadyInUse);
            }
        }

        if (phoneNumber is not null)
        {
            var existingPhoneUser = await userRepository.GetByPhoneNumberAsync(
                phoneNumber,
                cancellationToken);

            if (existingPhoneUser is not null &&
                existingPhoneUser.Id != user.Id)
            {
                return Result<UpdateProfileResult>.Failure(UserErrors.PhoneNumberAlreadyInUse);
            }
        }

        var updateResult = user.UpdateProfile(
            request.DisplayName,
            email,
            phoneNumber);

        if (updateResult.IsFailure)
            return Result<UpdateProfileResult>.Failure(updateResult.Errors);

        await using var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken);

        var identityResult =
            await identityService.UpdateUserContactInformationAsync(
                user.Id,
                user.Email,
                user.PhoneNumber,
                cancellationToken);

        if (identityResult.IsFailure)
        {
            await transaction.RollbackAsync(cancellationToken);

            return Result<UpdateProfileResult>.Failure(
                identityResult.Errors);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Result<UpdateProfileResult>.Success(
            new UpdateProfileResult(
                user.Id,
                user.DisplayName,
                user.Email,
                user.PhoneNumber,
                user.EmailVerifiedAt,
                user.PhoneVerifiedAt));
    }
}