namespace BinusMarketplace.Api.Data.Entities;


public class TrNotification
{
    public int Id { get; set; }
    public int RecipientId { get; set; }
    public int SenderId { get; set; }
    public int ProductId { get; set; }
    public int CommentId { get; set; }
    public string MessagePreview { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;

    public MsUser Recipient { get; set; } = null!;
    public MsUser Sender { get; set; } = null!;
    public MsProduct Product { get; set; } = null!;
}