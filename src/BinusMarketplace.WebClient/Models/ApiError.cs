namespace BinusMarketplace.WebClient.Models;

public record ApiError(int Status, string Message, Dictionary<string, string[]>? Errors = null);
