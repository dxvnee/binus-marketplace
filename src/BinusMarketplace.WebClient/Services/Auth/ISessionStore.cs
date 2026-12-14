using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public interface ISessionStore
{
    Task<UserSession?> LoadAsync();
    Task SaveAsync(UserSession session);
    Task ClearAsync();
}
