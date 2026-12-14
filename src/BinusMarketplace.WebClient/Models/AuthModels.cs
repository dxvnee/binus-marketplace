using BinusMarketplace.WebClient.Helpers;

namespace BinusMarketplace.WebClient.Models;

public record LoginRequest(string Username, string Password);

public record RegisterRequest(
    string Username, string FirstName, string LastName, string Password, string ConfirmPassword,
    DateOnly BirthDate, string Gender, string PhoneNumber, string Address);


public record UserSession(
    string Token, DateTime ExpiresAt, int UserId, string Username, string FullName, string? PhotoUrl)
{
    public bool IsExpired => ExpiresAt.AsUtc() <= DateTime.UtcNow;
}
