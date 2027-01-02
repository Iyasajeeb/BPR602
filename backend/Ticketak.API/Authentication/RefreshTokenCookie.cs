namespace Ticketak.API.Authentication;

public static class RefreshTokenCookie
{
    public const string Name = "__Host-ticketak.refresh";

    public static void Set(
        HttpResponse response,
        string refreshToken,
        DateTimeOffset expiresAtUtc)
    {
        response.Cookies.Append(
            Name,
            refreshToken,
            CreateOptions(expiresAtUtc));
    }

    public static void Delete(HttpResponse response)
    {
        response.Cookies.Delete(
            Name,
            CreateOptions());
    }
    private static CookieOptions CreateOptions(
    DateTimeOffset? expiresAtUtc = null)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = expiresAtUtc,
            IsEssential = true
        };
    }
}