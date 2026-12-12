namespace BinusMarketplace.WebClient.Models;

public record Comment(int Id, int UserId, string Name, string Text, bool IsSeller, DateTime CreatedAt);
public record CreateCommentRequest(string Text);

public record NotificationItem(
    int Id, string SenderName, string? SenderPhotoUrl, int ProductId,
    string MessagePreview, DateTime CreatedAt, bool IsRead);

public record NotificationList(int UnreadCount, List<NotificationItem> Items);
