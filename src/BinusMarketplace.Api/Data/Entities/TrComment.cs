namespace BinusMarketplace.Api.Data.Entities;

public class TrComment
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public MsProduct Product { get; set; } = null!;
    public MsUser User { get; set; } = null!;
}