using System.Globalization;
using System.Net.Http.Headers;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Api;

namespace BinusMarketplace.WebClient.Services;

public sealed class ProductService(IApiClient api) : IProductService
{
    private const string Base = "api/v1/products";

    public Task<PagedResult<ProductListItem>> GetMarketplaceAsync(ProductQuery query) =>
        api.GetAsync<PagedResult<ProductListItem>>($"{Base}/marketplace{ToQueryString(query)}");

    public Task<PagedResult<ProductListItem>> GetMineAsync(ProductQuery query) =>
        api.GetAsync<PagedResult<ProductListItem>>($"{Base}/mine{ToQueryString(query)}");

    public Task<ProductDetail> GetAsync(int id) => api.GetAsync<ProductDetail>($"{Base}/{id}");

    public async Task<int> CreateAsync(ProductInput input, IEnumerable<UploadFile> images)
    {
        var form = ToForm(input);
        AddFiles(form, "Images", images);
        var created = await api.SendAsync<CreatedProduct>(HttpMethod.Post, Base, form);
        return created.Id;
    }

    public Task UpdateAsync(int id, ProductInput input, IEnumerable<int> keepImageIds, IEnumerable<UploadFile> newImages)
    {
        var form = ToForm(input);
        foreach (var imageId in keepImageIds) form.Add(new StringContent(imageId.ToString()), "KeepImageIds");
        AddFiles(form, "NewImages", newImages);
        return api.SendAsync(HttpMethod.Put, $"{Base}/{id}", form);
    }

    public Task DeleteAsync(int id) => api.SendAsync(HttpMethod.Delete, $"{Base}/{id}");

    public Task MarkAsSoldAsync(int id) => api.SendAsync(HttpMethod.Patch, $"{Base}/{id}/sold");

    private static string ToQueryString(ProductQuery q) =>
        $"?search={Uri.EscapeDataString(q.Search ?? "")}&page={q.Page}&pageSize={q.PageSize}";

    private static MultipartFormDataContent ToForm(ProductInput input) => new()
    {
        { new StringContent(input.Name), "Name" },
        { new StringContent(input.Price.ToString(CultureInfo.InvariantCulture)), "Price" },
        { new StringContent(input.Description), "Description" }
    };

    private static void AddFiles(MultipartFormDataContent form, string field, IEnumerable<UploadFile> files)
    {
        foreach (var file in files)
        {
            var part = new ByteArrayContent(file.Content);
            part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            form.Add(part, field, file.FileName);
        }
    }
}
