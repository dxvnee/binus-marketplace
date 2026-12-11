namespace BinusMarketplace.Api.Data.Entities;

public class MsProduct
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsSold { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public MsUser Seller { get; set; } = null!;
    public ICollection<TrProductImage> Images { get; set; } = new List<TrProductImage>();
    public ICollection<TrComment> Comments { get; set; } = new List<TrComment>();
}

public class TrProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public MsProduct Product { get; set; } = null!;
}