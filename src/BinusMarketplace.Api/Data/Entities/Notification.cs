using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Data.Entities;



public class Notification
{
    public int Id { get; set; }
    public int RecipientId { get; set; }
    public int SenderId { get; set; }
    public int ProductId { get; set; }
    public string MessagePreview { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Sender { get; set; } = null!;
}