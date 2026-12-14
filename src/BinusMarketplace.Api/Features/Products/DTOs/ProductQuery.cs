namespace BinusMarketplace.Api.Features.Products.DTOs;

public class ProductQuery
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = AppConstants.DefaultPageSize;
}
