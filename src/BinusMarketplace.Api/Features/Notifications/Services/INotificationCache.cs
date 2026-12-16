using BinusMarketplace.Api.Features.Notifications.DTOs;

namespace BinusMarketplace.Api.Features.Notifications.Services;

public interface INotificationCache
{
    bool TryGet(int userId, out NotificationListDto value);
    void Set(int userId, NotificationListDto value);
    void Invalidate(int userId);
}
