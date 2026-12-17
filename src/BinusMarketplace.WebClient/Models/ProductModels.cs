namespace BinusMarketplace.WebClient.Models;

public record ProductInput(string Name, decimal Price, string Description);

public class PhotoItem
{
    public int? ExistingId { get; init; }
    public string? PreviewUrl { get; init; }
    public UploadFile? File { get; init; }
}

public record UploadFile(string FileName, string ContentType, byte[] Content);
