namespace BinusMarketplace.Api.Features.Products.DTOs;

public class UpdateProductRequest : ProductFieldsRequest
{
    public List<int> KeepImageIds { get; set; } = [];
    public List<IFormFile> NewImages { get; set; } = [];
}
