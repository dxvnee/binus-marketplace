namespace BinusMarketplace.Api.Features.Products.DTOs;

public record SellerInfoDto(int Id, string Name, string? PhotoUrl, DateTime? LastActiveAt);
