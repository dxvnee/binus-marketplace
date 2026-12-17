using Microsoft.AspNetCore.Http;

namespace BinusMarketplace.Api.Infrastructure;

public static class RefreshTokenCookie
{
    public static void Append(HttpResponse response, AuthCookieSettings settings, string token, DateTimeOffset expires) =>
        response.Cookies.Append(AuthCookieSettings.CookieName, token, Build(settings, expires));

    public static void Delete(HttpResponse response, AuthCookieSettings settings) =>
        response.Cookies.Delete(AuthCookieSettings.CookieName, Build(settings, DateTimeOffset.UtcNow.AddYears(-1)));

    public static string? Read(HttpRequest request) =>
        request.Cookies.TryGetValue(AuthCookieSettings.CookieName, out var token) && !string.IsNullOrWhiteSpace(token)
            ? token
            : null;

    private static CookieOptions Build(AuthCookieSettings settings, DateTimeOffset expires) => new()
    {
        HttpOnly = true,
        Secure = settings.Secure,
        SameSite = settings.SameSite,
        Path = settings.Path,
        Expires = expires,
        IsEssential = true
    };
}
