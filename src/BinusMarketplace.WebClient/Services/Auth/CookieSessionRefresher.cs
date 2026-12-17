using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.WebClient.Models;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class CookieSessionRefresher(HttpClient http, ILogger<CookieSessionRefresher> logger) : ISessionRefresher
{
    private const string RefreshUrl = "api/v1/auth/refresh";

    public async Task<UserSession?> RefreshAsync()
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, RefreshUrl);
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogDebug("Silent refresh ditolak server dengan status {Status}", (int)response.StatusCode);
                return null;
            }

            var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            return auth is null ? null : UserSession.From(auth);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or NotSupportedException)
        {
            logger.LogWarning(ex, "Silent refresh gagal karena masalah jaringan atau parsing");
            return null;
        }
    }
}
