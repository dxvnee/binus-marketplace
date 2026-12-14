namespace BinusMarketplace.Api.Dtos;

public record ProductListItemDto(int Id, string Name, decimal Price, string? ThumbnailUrl, bool IsSold);
