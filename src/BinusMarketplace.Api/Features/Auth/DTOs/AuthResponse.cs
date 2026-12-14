namespace BinusMarketplace.Api.Features.Auth.DTOs;


public record AuthResponse(string Token, DateTime ExpiresAt, int UserId, string Username, string FullName, string? PhotoUrl);
