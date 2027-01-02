namespace Ticketak.Application.Identity.UpdateProfile;

public sealed record UpdateProfileResult(
    Guid UserId,
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    DateTimeOffset? EmailVerifiedAt,
    DateTimeOffset? PhoneVerifiedAt);