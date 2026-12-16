using BinusMarketplace.Api.Features.Auth.DTOs;

namespace BinusMarketplace.Api.Features.Auth.Services;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}
