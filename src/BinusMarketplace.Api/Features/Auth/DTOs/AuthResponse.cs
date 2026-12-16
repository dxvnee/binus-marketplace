namespace BinusMarketplace.Api.Features.Auth.DTOs;

public record AuthResponse(
    string Token, DateTime ExpiresAt, string RefreshToken,
    int UserId, string Username, string FullName, string? PhotoUrl);
