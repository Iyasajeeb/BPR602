namespace Ticketak.Contracts.Identity.Profile;

public sealed record UpdateProfileResponse(
    Guid UserId,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    DateTimeOffset? EmailVerifiedAt,
    DateTimeOffset? PhoneVerifiedAt);