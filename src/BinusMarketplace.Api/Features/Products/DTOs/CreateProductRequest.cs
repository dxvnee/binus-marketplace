namespace BinusMarketplace.Api.Dtos;

public class CreateProductRequest : ProductFieldsRequest
{
    public List<IFormFile> Images { get; set; } = [];
}
