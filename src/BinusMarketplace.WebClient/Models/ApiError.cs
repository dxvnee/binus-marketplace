namespace BinusMarketplace.WebClient.Models;

/// <summary>Bentuk error standar dari API: { status, message, errors? }.</summary>
public record ApiError(int Status, string Message, Dictionary<string, string[]>? Errors = null);
