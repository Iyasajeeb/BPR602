using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity;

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
                return Result.Failure(UserErrors.EmailAlreadyInUse);
            }

            if (postgresException.ConstraintName == "ux_users_phone_number")
            {
                return Result.Failure(UserErrors.PhoneNumberAlreadyInUse);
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
        var applicationUser = await userManager.FindByIdAsync(
            userId.ToString());

        if (applicationUser is null)
            return false;

        var result = await signInManager.CheckPasswordSignInAsync(
            applicationUser,
            password,
            lockoutOnFailure: true);

        return result.Succeeded;
    }
    public async Task<Result> UpdateUserContactInformationAsync(
    Guid userId,
    string? email,
    string? phoneNumber,
    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var applicationUser = await userManager.FindByIdAsync(
            userId.ToString());

        if (applicationUser is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        email = string.IsNullOrWhiteSpace(email)
            ? null
            : email.Trim().ToLowerInvariant();

        phoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();

        var emailChanged = applicationUser.Email != email;
        var phoneChanged = applicationUser.PhoneNumber != phoneNumber;

        if (emailChanged)
        {
            var result = await userManager.SetEmailAsync(
                applicationUser,
                email);

            if (!result.Succeeded)
                return Result.Failure(result.Errors.Select(MapIdentityError).ToArray());

            applicationUser.EmailConfirmed = false;
        }

        if (phoneChanged)
        {
            var result = await userManager.SetPhoneNumberAsync(
                applicationUser,
                phoneNumber);

            if (!result.Succeeded)
                return Result.Failure(result.Errors.Select(MapIdentityError).ToArray());

            applicationUser.PhoneNumberConfirmed = false;
        }

        var updateResult = await userManager.UpdateAsync(applicationUser);

        if (!updateResult.Succeeded)
        {
            return Result.Failure(
                updateResult.Errors.Select(MapIdentityError).ToArray());
        }

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var applicationUser = await userManager.FindByIdAsync(
            userId.ToString());

        if (applicationUser is null)
        {
            return Result.Failure(
                UserErrors.NotFound);
        }

        var result = await userManager.ChangePasswordAsync(
            applicationUser,
            currentPassword,
            newPassword);

        if (result.Succeeded)
            return Result.Success();

        var errors = result.Errors.Select(error =>
            error.Code == "PasswordMismatch"
                ? Error.Unauthorized(
                    "Identity.InvalidCurrentPassword",
                    "The current password is incorrect.")
                : MapIdentityError(error));

        return Result.Failure(errors.ToArray());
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