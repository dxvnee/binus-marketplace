namespace BinusMarketplace.Api.Features.Products.DTOs;

public record ProductDetailDto(
    int Id, string Name, decimal Price, string Description, bool IsSold, bool IsOwner,
    List<ProductImageDto> Images, SellerInfoDto? Seller);
