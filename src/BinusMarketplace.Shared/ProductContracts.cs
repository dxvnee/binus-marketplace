namespace BinusMarketplace.Shared;

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalItems, int TotalPages);

public class ProductQuery
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = AppConstants.DefaultPageSize;
}

public record ProductListItemDto(int Id, string Name, decimal Price, string? ThumbnailUrl, bool IsSold);

public record ProductImageDto(int Id, string Url);

public record SellerInfoDto(int Id, string Name, string? PhotoUrl, DateTime? LastActiveAt);

public record ProductDetailDto(
    int Id, string Name, decimal Price, string Description, bool IsSold, bool IsOwner,
    List<ProductImageDto> Images, SellerInfoDto? Seller);

public record CreatedProduct(int Id);

public record PhotoUploadResult(string PhotoUrl);
