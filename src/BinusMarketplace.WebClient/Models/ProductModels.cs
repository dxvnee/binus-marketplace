namespace BinusMarketplace.WebClient.Models;

public record ProductQuery(string? Search, int Page, int PageSize);
public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalItems, int TotalPages);

public record ProductListItem(int Id, string Name, decimal Price, string? ThumbnailUrl, bool IsSold);
public record ProductImage(int Id, string Url);
public record SellerInfo(int Id, string Name, string? PhotoUrl, DateTime? LastActiveAt);

public record ProductDetail(
    int Id, string Name, decimal Price, string Description, bool IsSold, bool IsOwner,
    List<ProductImage> Images, SellerInfo? Seller);

/// <summary>Data teks produk yang sudah tervalidasi (dipakai Create dan Edit).</summary>
public record ProductInput(string Name, decimal Price, string Description);

public record CreatedProduct(int Id);

/// <summary>Foto pada form: foto lama (ExistingId) atau foto baru yang belum diunggah (File).</summary>
public class PhotoItem
{
    public int? ExistingId { get; init; }
    public string? PreviewUrl { get; init; }
    public UploadFile? File { get; init; }
}

public record UploadFile(string FileName, string ContentType, byte[] Content);
