using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services;

public interface INotificationService
{
    Task<NotificationList> GetAsync();
    Task MarkAllReadAsync();
}
