using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Api;
using System.Net.Http.Json;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class AuthService(IApiClient api, IAuthSession session) : IAuthService
{
    private const string Base = "api/v1/auth";

    public async Task LoginAsync(string username, string password)
    {
        var result = await api.SendAsync<UserSession>(
            HttpMethod.Post, $"{Base}/login", JsonContent.Create(new LoginRequest(username, password)));
        await session.SignInAsync(result);
    }

    public Task RegisterAsync(RegisterRequest request) =>
        api.SendAsync(HttpMethod.Post, $"{Base}/register", JsonContent.Create(request));

    public Task LogoutAsync() => session.SignOutAsync();
}
