using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Comments.DTOs;
using BinusMarketplace.Api.Features.Notifications.Services;

namespace BinusMarketplace.Api.Features.Comments.Services;

public class CommentService(AppDbContext db, ICurrentUser current, INotificationCache notificationCache) : ICommentService
{
    public async Task<List<CommentDto>> GetAsync(int productId)
    {
        var product = await FindVisibleProductAsync(productId);
        return await db.Comments.AsNoTracking()
            .Where(c => c.ProductId == productId)
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .Select(c => new CommentDto(
                c.Id, c.UserId, (c.User.FirstName + " " + c.User.LastName).Trim(),
                c.Text, c.UserId == product.SellerId, c.CreatedAt))
            .ToListAsync();
    }

    public async Task<CommentDto> AddAsync(int productId, CreateCommentRequest r)
    {
        var text = r.Text?.Trim();
        if (string.IsNullOrEmpty(text)) throw AppException.BadRequest("Komentar tidak boleh kosong");
        if (text.Length > AppConstants.MaxCommentLength) throw AppException.BadRequest("Komentar maksimal 500 karakter");

        var product = await FindVisibleProductAsync(productId);
        var user = await db.Users.FirstAsync(u => u.Id == current.Id);
        var now = DateTime.UtcNow;

        var comment = new Comment { ProductId = productId, UserId = user.Id, Text = text, CreatedAt = now };
        db.Comments.Add(comment);
        user.LastActiveAt = now;

        var notifySeller = product.SellerId != user.Id;
        if (notifySeller)
        {
            db.Notifications.Add(new Notification
            {
                RecipientId = product.SellerId,
                SenderId = user.Id,
                ProductId = productId,
                MessagePreview = text.Length > 200 ? text[..200] : text,
                CreatedAt = now
            });
        }

        await db.SaveChangesAsync();
        if (notifySeller) notificationCache.Invalidate(product.SellerId);
        return new CommentDto(comment.Id, user.Id, user.DisplayName(), text, user.Id == product.SellerId, now);
    }

    private async Task<Product> FindVisibleProductAsync(int id)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id)
                        ?? throw AppException.NotFound("Produk tidak ditemukan");
        if (product.IsSold && product.SellerId != current.Id)
            throw AppException.NotFound("Produk tidak ditemukan");
        return product;
    }
}
