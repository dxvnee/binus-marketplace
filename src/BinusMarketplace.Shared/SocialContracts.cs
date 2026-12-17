using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Shared;

public class CreateCommentRequest
{
    [Required(ErrorMessage = "Komentar tidak boleh kosong")]
    [MaxLength(AppConstants.MaxCommentLength, ErrorMessage = "Komentar maksimal 500 karakter")]
    public string Text { get; set; } = "";
}

public record CommentDto(int Id, int UserId, string Name, string Text, bool IsSeller, DateTime CreatedAt);

public record NotificationDto(
    int Id, string SenderName, string? SenderPhotoUrl, int ProductId,
    string MessagePreview, DateTime CreatedAt, bool IsRead);

public record NotificationListDto(int UnreadCount, List<NotificationDto> Items);
