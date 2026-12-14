using BinusMarketplace.Api.Features.Notifications.DTOs;

namespace BinusMarketplace.Api.Features.Notifications.Services;

public interface INotificationService
{
    Task<NotificationListDto> GetMineAsync();
    Task MarkAllReadAsync();
}