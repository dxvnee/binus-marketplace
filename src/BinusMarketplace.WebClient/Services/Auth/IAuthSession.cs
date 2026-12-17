using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public interface IAuthSession
{
    UserSession? Current { get; }
    event Action? Changed;

    Task InitializeAsync();
    Task<string?> RefreshAsync();
    Task SignInAsync(UserSession session);
    Task SignOutAsync();
    Task UpdatePhotoAsync(string? photoUrl);
}
