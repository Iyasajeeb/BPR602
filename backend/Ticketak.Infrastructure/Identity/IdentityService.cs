using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Domain.Common.Results;

namespace Ticketak.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager)
    : IIdentityService
{
    public async Task<Result> CreateUserAsync(
        Guid userId,
        string? email,
        string? phoneNumber,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var applicationUser = new ApplicationUser
        {
            Id = userId,
            UserName = $"usr_{userId:N}",
            Email = email,
            PhoneNumber = phoneNumber,
            EmailConfirmed = false,
            PhoneNumberConfirmed = false
        };

        try
        {
            var identityResult = await userManager.CreateAsync(
                applicationUser,
                password);

            if (identityResult.Succeeded)
                return Result.Success();

            var errors = identityResult.Errors
                .Select(MapIdentityError)
                .ToArray();

            return Result.Failure(errors);
        }
        catch (DbUpdateException exception)
            when (exception.GetBaseException() is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            } postgresException)
        {
            if (postgresException.ConstraintName == "ux_users_email")
            {
                return Result.Failure(
                    Error.Conflict(
                        "User.EmailAlreadyInUse",
                        "This email address is already registered."));
            }

            if (postgresException.ConstraintName == "ux_users_phone_number")
            {
                return Result.Failure(
                    Error.Conflict(
                        "User.PhoneNumberAlreadyInUse",
                        "This phone number is already registered."));
            }

            // Preserve the original exception and stack trace.
            throw;
        }
    }

    public async Task<bool> CheckPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var applicationUser = await userManager.FindByIdAsync(
            userId.ToString());

        if (applicationUser is null)
            return false;

        var signInResult =
            await signInManager.CheckPasswordSignInAsync(
                applicationUser,
                password,
                lockoutOnFailure: true);

        return signInResult.Succeeded;
    }

    private static Error MapIdentityError(
        IdentityError identityError)
    {
        return identityError.Code switch
        {
            "DuplicateEmail" or "DuplicateUserName" =>
                Error.Conflict(
                    $"Identity.{identityError.Code}",
                    identityError.Description),

            _ => Error.Validation(
                $"Identity.{identityError.Code}",
                identityError.Description)
        };
    }
}