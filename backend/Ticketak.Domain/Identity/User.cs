
using Ticketak.Domain.Common.Abstractions;
using Ticketak.Domain.Common.Results;
using Ticketak.Domain.Identity.Events;

namespace Ticketak.Domain.Identity;

public enum UserAccountStatus
{
    Active = 1,
    Suspended = 2,
    Deactivated = 3
}

public sealed class User : AggregateRoot
{
    public string? Email { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string DisplayName { get; private set; } = null!;

    public UserAccountStatus AccountStatus { get; private set; }

    public DateTimeOffset? EmailVerifiedAt { get; private set; }

    public DateTimeOffset? PhoneVerifiedAt { get; private set; }

    public bool HasVerifiedContact =>
        EmailVerifiedAt.HasValue || PhoneVerifiedAt.HasValue;

    private User()
    {
        // For EF Core
    }

    private User(
        string displayName,
        string? email,
        string? phoneNumber)
    {
        DisplayName = displayName;
        Email = email;
        PhoneNumber = phoneNumber;
        AccountStatus = UserAccountStatus.Active;
    }

    public static Result<User> Create(
        string displayName,
        string? email,
        string? phoneNumber)
    {
        displayName = displayName?.Trim() ?? string.Empty;
        email = NormalizeEmail(email);
        phoneNumber = NormalizePhoneNumber(phoneNumber);

        if (string.IsNullOrWhiteSpace(displayName))
        {
            return Result<User>.Failure(
                UserErrors.DisplayNameRequired);
        }

        if (email is null && phoneNumber is null)
        {
            return Result<User>.Failure(
                UserErrors.ContactInformationRequired);
        }

        var user = new User(
            displayName,
            email,
            phoneNumber);

        user.RaiseDomainEvent(
            new UserRegisteredEvent(user.Id));

        return Result<User>.Success(user);
    }

    public Result UpdateProfile(
        string displayName,
        string? email,
        string? phoneNumber)
    {
        displayName = displayName?.Trim() ?? string.Empty;
        email = NormalizeEmail(email);
        phoneNumber = NormalizePhoneNumber(phoneNumber);

        if (AccountStatus == UserAccountStatus.Deactivated)
        {
            return Result.Failure(
                UserErrors.AlreadyDeactivated);
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            return Result.Failure(
                UserErrors.DisplayNameRequired);
        }

        if (email is null && phoneNumber is null)
        {
            return Result.Failure(
                UserErrors.ContactInformationRequired);
        }

        // Reset verification only when the contact value changes.
        if (Email != email)
            EmailVerifiedAt = null;

        if (PhoneNumber != phoneNumber)
            PhoneVerifiedAt = null;

        DisplayName = displayName;
        Email = email;
        PhoneNumber = phoneNumber;

        return Result.Success();
    }

    public Result VerifyEmail(DateTimeOffset verifiedAtUtc)
    {
        if (Email is null)
        {
            return Result.Failure(
                UserErrors.EmailNotAvailable);
        }

        EmailVerifiedAt = verifiedAtUtc.ToUniversalTime();

        return Result.Success();
    }

    public Result VerifyPhoneNumber(DateTimeOffset verifiedAtUtc)
    {
        if (PhoneNumber is null)
        {
            return Result.Failure(
                UserErrors.PhoneNumberNotAvailable);
        }

        PhoneVerifiedAt = verifiedAtUtc.ToUniversalTime();

        return Result.Success();
    }

    public Result Suspend()
    {
        if (AccountStatus == UserAccountStatus.Deactivated)
        {
            return Result.Failure(
                UserErrors.AlreadyDeactivated);
        }

        if (AccountStatus == UserAccountStatus.Suspended)
        {
            return Result.Failure(
                UserErrors.AlreadySuspended);
        }

        AccountStatus = UserAccountStatus.Suspended;

        return Result.Success();
    }

    public Result Reactivate()
    {
        if (AccountStatus != UserAccountStatus.Suspended)
        {
            return Result.Failure(
                UserErrors.CannotReactivate);
        }

        AccountStatus = UserAccountStatus.Active;

        return Result.Success();
    }

    public Result Deactivate()
    {
        if (AccountStatus == UserAccountStatus.Deactivated)
        {
            return Result.Failure(
                UserErrors.AlreadyDeactivated);
        }

        AccountStatus = UserAccountStatus.Deactivated;

        return Result.Success();
    }

    private static string? NormalizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        return email.Trim().ToLowerInvariant();
    }

    private static string? NormalizePhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return null;

        return phoneNumber.Trim();
    }
}
