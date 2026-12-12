using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

/// <summary>Penyimpanan sesi di browser storage.</summary>
public interface ISessionStore
{
    Task<UserSession?> LoadAsync();
    Task SaveAsync(UserSession session);
    Task ClearAsync();
}
