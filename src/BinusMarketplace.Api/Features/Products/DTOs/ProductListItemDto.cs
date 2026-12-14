namespace BinusMarketplace.Api.Features.Products.DTOs;

public record ProductListItemDto(int Id, string Name, decimal Price, string? ThumbnailUrl, bool IsSold);
