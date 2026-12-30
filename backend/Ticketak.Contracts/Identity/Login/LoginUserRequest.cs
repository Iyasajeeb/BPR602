namespace Ticketak.Contracts.Identity.Login;

public sealed record LoginUserRequest(
    string Identifier,
    string Password);