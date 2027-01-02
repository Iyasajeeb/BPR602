namespace Ticketak.Contracts.Identity.Profile;

public sealed record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword);