using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services;

public interface IProductService
{
    Task<PagedResult<ProductListItem>> GetMarketplaceAsync(ProductQuery query);
    Task<PagedResult<ProductListItem>> GetMineAsync(ProductQuery query);
    Task<ProductDetail> GetAsync(int id);
    Task<int> CreateAsync(ProductInput input, IEnumerable<UploadFile> images);
    Task UpdateAsync(int id, ProductInput input, IEnumerable<int> keepImageIds, IEnumerable<UploadFile> newImages);
    Task DeleteAsync(int id);
    Task MarkAsSoldAsync(int id);
}
