using BinusMarketplace.WebClient.Helpers;

namespace BinusMarketplace.WebClient.Models;

public record LoginRequest(string Username, string Password);

public record RegisterRequest(
    string Username, string FirstName, string LastName, string Password, string ConfirmPassword,
    DateOnly BirthDate, string Gender, string PhoneNumber, string Address);

public record RefreshRequest(string RefreshToken);

public record UserSession(
    string Token, DateTime ExpiresAt, string? RefreshToken, int UserId, string Username, string FullName, string? PhotoUrl)
{
    public bool IsExpired => ExpiresAt.AsUtc() <= DateTime.UtcNow;

    public bool IsUsable => !IsExpired || !string.IsNullOrEmpty(RefreshToken);
}
