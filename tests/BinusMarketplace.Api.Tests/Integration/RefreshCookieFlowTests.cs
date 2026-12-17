using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.Api.Tests.Support;
using BinusMarketplace.Shared;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BinusMarketplace.Api.Tests.Integration;

public class RefreshCookieFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string CookieName = "bm_refresh";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private HttpClient NewClient() =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = false,
            AllowAutoRedirect = false
        });

    private static RegisterRequest NewRegister(string username) => new()
    {
        Username = username,
        FirstName = "Cookie",
        LastName = "Tester",
        Password = "Rahasia123!",
        ConfirmPassword = "Rahasia123!",
        BirthDate = new DateOnly(2000, 1, 1),
        Gender = "Male",
        PhoneNumber = "081300000000",
        Address = "Jl. Cookie No. 1"
    };

    private static async Task<HttpResponseMessage> RegisterAndLoginAsync(HttpClient client, string username)
    {
        var register = await client.PostAsJsonAsync("/api/v1/auth/register", NewRegister(username));
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);

        var login = await client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest { Username = username, Password = "Rahasia123!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        return login;
    }

    private static HttpRequestMessage WithCookie(HttpMethod method, string path, string cookieValue)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add("Cookie", $"{CookieName}={cookieValue}");
        return request;
    }

    private static string? FindSetCookie(HttpResponseMessage response, string name)
    {
        if (!response.Headers.TryGetValues("Set-Cookie", out var values)) return null;
        return values.FirstOrDefault(v => v.StartsWith($"{name}=", StringComparison.OrdinalIgnoreCase));
    }

    private static string? CookieValue(string? setCookieHeader)
    {
        if (setCookieHeader is null) return null;
        var first = setCookieHeader.Split(';', 2)[0];
        var index = first.IndexOf('=');
        return index < 0 ? null : first[(index + 1)..];
    }

    [Fact]
    public async Task Login_menulis_refresh_cookie_httponly_dan_tidak_mengirim_token_di_body()
    {
        var client = NewClient();
        var username = $"cookie_{Guid.NewGuid():N}"[..20];

        var login = await RegisterAndLoginAsync(client, username);

        var header = FindSetCookie(login, CookieName);
        Assert.NotNull(header);
        Assert.Contains("httponly", header!, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/v1/auth", header!, StringComparison.OrdinalIgnoreCase);
        Assert.False(string.IsNullOrWhiteSpace(CookieValue(header)));

        var raw = await login.Content.ReadAsStringAsync();
        Assert.DoesNotContain("refreshToken", raw, StringComparison.OrdinalIgnoreCase);

        var auth = JsonSerializer.Deserialize<AuthResponse>(raw, Json);
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.Token));
    }

    [Fact]
    public async Task Refresh_dengan_cookie_mengembalikan_token_baru_dan_merotasi_cookie()
    {
        var client = NewClient();
        var username = $"cookie_{Guid.NewGuid():N}"[..20];
        var login = await RegisterAndLoginAsync(client, username);
        var cookie = CookieValue(FindSetCookie(login, CookieName));
        Assert.NotNull(cookie);

        using var request = WithCookie(HttpMethod.Post, "/api/v1/auth/refresh", cookie!);
        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(Json);
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.Token));

        var rotated = CookieValue(FindSetCookie(response, CookieName));
        Assert.False(string.IsNullOrWhiteSpace(rotated));
        Assert.NotEqual(cookie, rotated);
    }

    [Fact]
    public async Task Refresh_tanpa_cookie_menghasilkan_401()
    {
        var client = NewClient();

        var response = await client.PostAsync("/api/v1/auth/refresh", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_menghapus_refresh_cookie()
    {
        var client = NewClient();
        var username = $"cookie_{Guid.NewGuid():N}"[..20];
        var login = await RegisterAndLoginAsync(client, username);
        var cookie = CookieValue(FindSetCookie(login, CookieName));
        Assert.NotNull(cookie);

        using var request = WithCookie(HttpMethod.Post, "/api/v1/auth/logout", cookie!);
        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var cleared = FindSetCookie(response, CookieName);
        Assert.NotNull(cleared);
        Assert.True(string.IsNullOrEmpty(CookieValue(cleared)));
    }

    [Fact]
    public async Task Refresh_setelah_logout_ditolak_401()
    {
        var client = NewClient();
        var username = $"cookie_{Guid.NewGuid():N}"[..20];
        var login = await RegisterAndLoginAsync(client, username);
        var cookie = CookieValue(FindSetCookie(login, CookieName));
        Assert.NotNull(cookie);

        using (var logout = WithCookie(HttpMethod.Post, "/api/v1/auth/logout", cookie!))
        {
            var logoutResponse = await client.SendAsync(logout);
            Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);
        }

        using var refresh = WithCookie(HttpMethod.Post, "/api/v1/auth/refresh", cookie!);
        var refreshResponse = await client.SendAsync(refresh);

        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }
}
