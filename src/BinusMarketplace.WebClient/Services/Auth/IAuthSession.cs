using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

/// <summary>State autentikasi di WebClient: token + data pengguna yang sedang login.</summary>
public interface IAuthSession
{
    UserSession? Current { get; }
    event Action? Changed;

    /// <summary>Memuat sesi dari browser storage (hanya sekali).</summary>
    Task InitializeAsync();
    Task SignInAsync(UserSession session);
    Task SignOutAsync();
    Task UpdatePhotoAsync(string? photoUrl);
}
