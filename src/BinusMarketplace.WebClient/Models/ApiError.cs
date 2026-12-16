namespace BinusMarketplace.WebClient.Models;

public record ApiError(string? Title, string? Detail, int? Status, Dictionary<string, string[]>? Errors)
{
    public string? Message => string.IsNullOrWhiteSpace(Detail) ? Title : Detail;
}
