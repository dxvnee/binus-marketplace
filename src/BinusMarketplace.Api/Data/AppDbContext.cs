using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<MsUser> MsUsers => Set<MsUser>();
    public DbSet<MsProduct> MsProducts => Set<MsProduct>();
    public DbSet<TrProductImage> TrProductImages => Set<TrProductImage>();
    public DbSet<TrComment> TrComments => Set<TrComment>();
    public DbSet<TrNotification> TrNotifications => Set<TrNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MsUser>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            e.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Gender).HasMaxLength(20).IsRequired();
            e.Property(u => u.Phone).HasMaxLength(20).IsRequired();
            e.Property(u => u.Address).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<MsProduct>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(150).IsRequired();
            e.Property(p => p.Price).HasColumnType("decimal(18,0)");
            e.Property(p => p.Description).HasMaxLength(2000).IsRequired();

            e.HasOne(p => p.Seller)
             .WithMany(u => u.Products)
             .HasForeignKey(p => p.SellerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TrProductImage>(e =>
        {
            e.HasOne(i => i.Product)
             .WithMany(p => p.Images)
             .HasForeignKey(i => i.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TrComment>(e =>
        {
            e.Property(c => c.Content).HasMaxLength(500).IsRequired();

            e.HasOne(c => c.Product)
             .WithMany(p => p.Comments)
             .HasForeignKey(c => c.ProductId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(c => c.User)
             .WithMany(u => u.Comments)
             .HasForeignKey(c => c.UserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TrNotification>(e =>
        {
            e.Property(n => n.MessagePreview).HasMaxLength(200).IsRequired();

            e.HasOne(n => n.Recipient)
             .WithMany()
             .HasForeignKey(n => n.RecipientId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(n => n.Sender)
             .WithMany()
             .HasForeignKey(n => n.SenderId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(n => n.Product)
             .WithMany()
             .HasForeignKey(n => n.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}