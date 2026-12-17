using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public interface ISessionRefresher
{
    Task<UserSession?> RefreshAsync();
}
