namespace Ticketak.Contracts.Identity.Register;

public sealed record RegisterUserRequest(
    string DisplayName,
    string? Email,
    string? PhoneNumber,
    string Password);