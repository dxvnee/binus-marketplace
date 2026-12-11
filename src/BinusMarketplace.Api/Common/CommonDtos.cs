namespace BinusMarketplace.Api.Dtos;

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalItems, int TotalPages);

public class ProductQuery
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = AppConstants.DefaultPageSize;
}
