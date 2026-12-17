using System.Net.Http.Json;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Api;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class AuthService(IApiClient api, IAuthSession session, ILogger<AuthService> logger) : IAuthService
{
    private const string Base = "api/v1/auth";

    public async Task LoginAsync(string username, string password)
    {
        var response = await api.SendAsync<AuthResponse>(
            HttpMethod.Post, $"{Base}/login",
            JsonContent.Create(new LoginRequest { Username = username, Password = password }));
        await session.SignInAsync(UserSession.From(response));
    }

    public Task RegisterAsync(RegisterRequest request) =>
        api.SendAsync(HttpMethod.Post, $"{Base}/register", JsonContent.Create(request));

    public async Task LogoutAsync()
    {
        try
        {
            await api.SendAsync(HttpMethod.Post, $"{Base}/logout");
        }
        catch (ApiException ex)
        {
            logger.LogWarning(ex, "Gagal revokasi sesi di server saat logout");
        }

        await session.SignOutAsync();
    }
}
