namespace BinusMarketplace.Api.Common;

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalItems, int TotalPages);
