namespace Ticketak.API.Security;

public static class IdentityRateLimitPolicies
{
    public const string Register = "identity-register";
    public const string Login = "identity-login";
    public const string Refresh = "identity-refresh";
}