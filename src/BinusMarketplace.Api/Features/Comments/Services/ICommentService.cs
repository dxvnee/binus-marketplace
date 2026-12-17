namespace BinusMarketplace.Api.Features.Comments.Services;

public interface ICommentService
{
    Task<List<CommentDto>> GetAsync(int productId);
    Task<CommentDto> AddAsync(int productId, CreateCommentRequest request);
}
