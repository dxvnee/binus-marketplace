using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public interface IAuthService
{
    Task LoginAsync(string username, string password);
    Task RegisterAsync(RegisterRequest request);
    Task LogoutAsync();
}
