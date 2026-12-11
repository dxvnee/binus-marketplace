using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Dtos;

public record ProductListItemDto(int Id, string Name, decimal Price, string? ThumbnailUrl, bool IsSold);
public record ProductImageDto(int Id, string Url);
public record SellerInfoDto(int Id, string Name, string? PhotoUrl, DateTime? LastActiveAt);

public record ProductDetailDto(
    int Id, string Name, decimal Price, string Description, bool IsSold, bool IsOwner,
    List<ProductImageDto> Images, SellerInfoDto? Seller);

public abstract class ProductFieldsRequest
{
    [Required(ErrorMessage = "Item Name wajib diisi")]
    [StringLength(150, ErrorMessage = "Item Name maksimal 150 karakter")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Price wajib diisi")]
    [Range(0.01, 999999999999.0, ErrorMessage = "Price harus berupa angka lebih besar dari 0")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Description wajib diisi")]
    [StringLength(AppConstants.MaxDescriptionLength, ErrorMessage = "Description maksimal 2000 karakter")]
    public string Description { get; set; } = "";
}

public class CreateProductRequest : ProductFieldsRequest
{
    public List<IFormFile> Images { get; set; } = [];
}

public class UpdateProductRequest : ProductFieldsRequest
{
    public List<int> KeepImageIds { get; set; } = [];
    public List<IFormFile> NewImages { get; set; } = [];
}
