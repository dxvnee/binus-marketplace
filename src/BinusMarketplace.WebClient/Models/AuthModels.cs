using BinusMarketplace.WebClient.Helpers;

namespace BinusMarketplace.WebClient.Models;

public sealed record UserSession(
    string Token, DateTime ExpiresAt, int UserId, string Username, string FullName, string? PhotoUrl)
{
    public bool IsExpired => ExpiresAt.AsUtc() <= DateTime.UtcNow;

    public bool IsUsable => !IsExpired;

    public static UserSession From(AuthResponse auth) =>
        new(auth.Token, auth.ExpiresAt, auth.UserId, auth.Username, auth.FullName, auth.PhotoUrl);
}
