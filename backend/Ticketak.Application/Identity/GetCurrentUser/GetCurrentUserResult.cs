namespace Ticketak.Application.Identity.GetCurrentUser;

public sealed record GetCurrentUserResult(
    Guid UserId,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    string AccountStatus,
    DateTimeOffset? EmailVerifiedAt,
    DateTimeOffset? PhoneVerifiedAt);