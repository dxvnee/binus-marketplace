using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Api;

namespace BinusMarketplace.WebClient.Services;

public sealed class NotificationService(IApiClient api) : INotificationService
{
    private const string Base = "api/v1/notifications";

    public Task<NotificationList> GetAsync() => api.GetAsync<NotificationList>(Base);

    public Task MarkAllReadAsync() => api.SendAsync(HttpMethod.Post, $"{Base}/read-all");
}
