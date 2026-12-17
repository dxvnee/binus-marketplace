using Microsoft.AspNetCore.Http;

namespace BinusMarketplace.Api.Infrastructure;

public class AuthCookieSettings
{
    public const string SectionName = "Auth:Cookie";
    public const string CookieName = "bm_refresh";

    public bool Secure { get; set; } = true;

    public SameSiteMode SameSite { get; set; } = SameSiteMode.Lax;

    public string Path { get; set; } = "/api/v1/auth";
}
