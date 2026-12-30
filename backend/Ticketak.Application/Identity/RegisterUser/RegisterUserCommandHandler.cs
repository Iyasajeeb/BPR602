using MediatR;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Application.Abstractions.Events;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;

namespace Ticketak.Application.Identity.Commands.RegisterUser;

public sealed class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IIdentityService identityService,
    IUnitOfWork unitOfWork,
    IDomainEventDispatcher domainEventDispatcher)
    : IRequestHandler<RegisterUserCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var userResult = User.Create(
            request.DisplayName,
            request.Email,
            request.PhoneNumber);

        if (userResult.IsFailure)
            return Result<Guid>.Failure(userResult.Errors);

        var user = userResult.Value;

        Domain.Common.Events.DomainEvent[] domainEvents;

        await using (var transaction =
            await unitOfWork.BeginTransactionAsync(cancellationToken))
        {
            // Check contact uniqueness before creating Identity credentials.
            if (user.Email is not null)
            {
                var existingEmail = await userRepository.GetByEmailAsync(
                    user.Email,
                    cancellationToken);

                if (existingEmail is not null)
                {
                    return Result<Guid>.Failure(
                        UserErrors.EmailAlreadyInUse);
                }
            }

            if (user.PhoneNumber is not null)
            {
                var existingPhone = await userRepository.GetByPhoneNumberAsync(
                    user.PhoneNumber,
                    cancellationToken);

                if (existingPhone is not null)
                {
                    return Result<Guid>.Failure(
                        UserErrors.PhoneNumberAlreadyInUse);
                }
            }

            await userRepository.AddAsync(user, cancellationToken);

            var identityResult = await identityService.CreateUserAsync(
                user.Id,
                user.Email,
                user.PhoneNumber,
                request.Password,
                cancellationToken);

            if (identityResult.IsFailure)
            {
                await transaction.RollbackAsync(cancellationToken);

                return Result<Guid>.Failure(identityResult.Errors);
            }

            domainEvents = user.DomainEvents.ToArray();

            await transaction.CommitAsync(cancellationToken);
        }

        await domainEventDispatcher.DispatchAsync(
            domainEvents,
            cancellationToken);

        user.ClearDomainEvents();

        return Result<Guid>.Success(user.Id);
    }
}