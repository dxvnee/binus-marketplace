namespace BinusMarketplace.Api.Dtos;

public class UpdateProductRequest : ProductFieldsRequest
{
    public List<int> KeepImageIds { get; set; } = [];
    public List<IFormFile> NewImages { get; set; } = [];
}
