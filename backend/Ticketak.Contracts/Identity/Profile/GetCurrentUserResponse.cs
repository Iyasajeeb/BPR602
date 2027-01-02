namespace Ticketak.Contracts.Identity.Profile;

public sealed record GetCurrentUserResponse(
    Guid UserId,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    string AccountStatus,
    DateTimeOffset? EmailVerifiedAt,
    DateTimeOffset? PhoneVerifiedAt);