namespace Ticketak.API.Security;

public static class RequestOriginValidator
{
    public static bool IsAllowed(
        HttpRequest request,
        IConfiguration configuration)
    {
        if (!request.Headers.TryGetValue(
            "Origin",
            out var originValues))
        {
            return false;
        }

        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        return allowedOrigins.Contains(
            originValues.ToString(),
            StringComparer.OrdinalIgnoreCase);
    }
}