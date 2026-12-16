using BinusMarketplace.Api.Features.Notifications.DTOs;
using Microsoft.Extensions.Caching.Memory;

namespace BinusMarketplace.Api.Features.Notifications.Services;

public sealed class NotificationCache(IMemoryCache cache) : INotificationCache
{
    private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(30);

    public bool TryGet(int userId, out NotificationListDto value) =>
        cache.TryGetValue(Key(userId), out value!);

    public void Set(int userId, NotificationListDto value) =>
        cache.Set(Key(userId), value, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = Ttl
        });

    public void Invalidate(int userId) => cache.Remove(Key(userId));

    private static string Key(int userId) => $"notifications:{userId}";
}
