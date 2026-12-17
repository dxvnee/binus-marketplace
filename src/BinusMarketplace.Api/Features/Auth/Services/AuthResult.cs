namespace BinusMarketplace.Api.Features.Auth.Services;

public record AuthResult(AuthResponse Response, string RefreshToken);
