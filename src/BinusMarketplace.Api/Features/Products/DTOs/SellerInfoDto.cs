namespace BinusMarketplace.Api.Dtos;

public record SellerInfoDto(int Id, string Name, string? PhotoUrl, DateTime? LastActiveAt);
