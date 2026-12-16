using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Notifications.DTOs;

namespace BinusMarketplace.Api.Features.Notifications.Services;

public class NotificationService(AppDbContext db, ICurrentUser current, INotificationCache cache) : INotificationService
{
    private const int MaxItems = 20;

    public async Task<NotificationListDto> GetMineAsync()
    {
        var me = current.Id;
        if (cache.TryGet(me, out var cached)) return cached;

        var query = db.Notifications.AsNoTracking().Where(n => n.RecipientId == me);

        var unread = await query.CountAsync(n => !n.IsRead);
        var items = await query.OrderByDescending(n => n.CreatedAt).Take(MaxItems)
            .Select(n => new NotificationDto(
                n.Id, (n.Sender.FirstName + " " + n.Sender.LastName).Trim(), n.Sender.PhotoPath,
                n.ProductId, n.MessagePreview, n.CreatedAt, n.IsRead))
            .ToListAsync();

        var result = new NotificationListDto(unread, items);
        cache.Set(me, result);
        return result;
    }

    public async Task MarkAllReadAsync()
    {
        var me = current.Id;
        await db.Notifications.Where(n => n.RecipientId == me && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

        cache.Invalidate(me);
    }
}
