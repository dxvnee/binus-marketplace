namespace BinusMarketplace.Api.Features.Products.DTOs;

public class CreateProductRequest : ProductFieldsRequest
{
    public List<IFormFile> Images { get; set; } = [];
}
