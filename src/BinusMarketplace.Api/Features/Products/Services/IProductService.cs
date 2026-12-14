using BinusMarketplace.Api.Features.Products.DTOs;

namespace BinusMarketplace.Api.Features.Products.Services;

public interface IProductService
{
    Task<PagedResult<ProductListItemDto>> GetMarketplaceAsync(ProductQuery query);
    Task<PagedResult<ProductListItemDto>> GetMineAsync(ProductQuery query);
    Task<ProductDetailDto> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProductRequest request);
    Task UpdateAsync(int id, UpdateProductRequest request);
    Task DeleteAsync(int id);
    Task MarkAsSoldAsync(int id);
}