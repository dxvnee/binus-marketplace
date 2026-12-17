using System.Net.Http.Json;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Api;

namespace BinusMarketplace.WebClient.Services;

public sealed class CommentService(IApiClient api) : ICommentService
{
    private static string Url(int productId) => $"api/v1/products/{productId}/comments";

    public Task<List<Comment>> GetAsync(int productId) => api.GetAsync<List<Comment>>(Url(productId));

    public Task<Comment> AddAsync(int productId, string text) =>
        api.SendAsync<Comment>(HttpMethod.Post, Url(productId), JsonContent.Create(new CreateCommentRequest { Text = text }));
}
