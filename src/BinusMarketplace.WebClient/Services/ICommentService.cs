using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services;

public interface ICommentService
{
    Task<List<Comment>> GetAsync(int productId);
    Task<Comment> AddAsync(int productId, string text);
}
