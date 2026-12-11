namespace BinusMarketplace.Api.Features.Notifications.Dtos;

public record NotificationDto(
    int Id, string SenderName, string? SenderPhotoUrl, int ProductId,
    string MessagePreview, DateTime CreatedAt, bool IsRead);

public record NotificationListDto(int UnreadCount, List<NotificationDto> Items);
