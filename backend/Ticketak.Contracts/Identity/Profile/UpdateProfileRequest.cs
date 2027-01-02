namespace Ticketak.Contracts.Identity.Profile;

public sealed record UpdateProfileRequest(
    string DisplayName,
    string? Email,
    string? PhoneNumber);