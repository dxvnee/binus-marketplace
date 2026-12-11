using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Data.Entities;


public class Product
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public bool IsSold { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public User Seller { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

