using BinusMarketplace.Api.Common;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Products.DTOs;
using BinusMarketplace.Api.Features.Products.Services;
using BinusMarketplace.Api.Infrastructure;
using BinusMarketplace.Api.Tests.Support;
using BinusMarketplace.Shared;

namespace BinusMarketplace.Api.Tests.Features;

public class ProductServiceTests
{
    private sealed class StubCurrentUser(int id) : ICurrentUser
    {
        public int Id { get; } = id;
    }

    private sealed class StubFileStorage : IFileStorage
    {
        public Task<string> SaveAsync(IFormFile file, string folder) => Task.FromResult($"/uploads/{folder}/stub.jpg");
        public void Delete(string? relativePath) { }
    }

    private static ProductService CreateSut(AppDbContext db, int userId) =>
        new(db, new StubCurrentUser(userId), new StubFileStorage());

    private static Product NewProduct(int sellerId, string name, bool isSold = false) => new()
    {
        SellerId = sellerId,
        Name = name,
        Price = 1000,
        Description = "desc",
        IsSold = isSold,
        CreatedAt = DateTime.UtcNow
    };

    private static User NewUser(int id) => new()
    {
        Id = id,
        Username = $"user{id}",
        PasswordHash = "x",
        FirstName = "User",
        LastName = id.ToString(),
        BirthDate = new DateOnly(2000, 1, 1),
        Gender = "Male",
        PhoneNumber = "0800000000",
        Address = "Jl. Testing",
        CreatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task GetMarketplace_mengecualikan_produk_sendiri_dan_yang_terjual()
    {
        await using var db = TestDb.Create();
        db.Products.AddRange(
            NewProduct(1, "Punya sendiri"),
            NewProduct(2, "Punya orang lain"),
            NewProduct(3, "Sudah terjual", isSold: true));
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 1);
        var result = await sut.GetMarketplaceAsync(new ProductQuery());

        var item = Assert.Single(result.Items);
        Assert.Equal("Punya orang lain", item.Name);
    }

    [Fact]
    public async Task GetMine_hanya_mengembalikan_produk_milik_user()
    {
        await using var db = TestDb.Create();
        db.Products.AddRange(NewProduct(1, "Milik saya"), NewProduct(2, "Milik orang lain"));
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 1);
        var result = await sut.GetMineAsync(new ProductQuery());

        var item = Assert.Single(result.Items);
        Assert.Equal("Milik saya", item.Name);
    }

    [Fact]
    public async Task GetMarketplace_menerapkan_pencarian_nama()
    {
        await using var db = TestDb.Create();
        db.Products.AddRange(NewProduct(2, "Raket Padel"), NewProduct(2, "Sepatu Lari"));
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 1);
        var result = await sut.GetMarketplaceAsync(new ProductQuery { Search = "Raket" });

        var item = Assert.Single(result.Items);
        Assert.Equal("Raket Padel", item.Name);
    }

    [Fact]
    public async Task GetById_mengembalikan_404_untuk_produk_terjual_bagi_non_pemilik()
    {
        await using var db = TestDb.Create();
        var product = NewProduct(2, "Sudah terjual", isSold: true);
        db.Users.Add(NewUser(2));
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 1);

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.GetByIdAsync(product.Id));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task GetById_mengizinkan_pemilik_melihat_produk_terjual()
    {
        await using var db = TestDb.Create();
        var product = NewProduct(2, "Sudah terjual", isSold: true);
        db.Users.Add(NewUser(2));
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 2);
        var detail = await sut.GetByIdAsync(product.Id);

        Assert.True(detail.IsOwner);
        Assert.True(detail.IsSold);
        Assert.Null(detail.Seller);
    }

    [Fact]
    public async Task Delete_menolak_non_pemilik_dengan_403()
    {
        await using var db = TestDb.Create();
        var product = NewProduct(2, "Punya orang lain");
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 1);

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.DeleteAsync(product.Id));
        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public async Task MarkAsSold_mengubah_status_produk()
    {
        await using var db = TestDb.Create();
        var product = NewProduct(1, "Produk saya");
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var sut = CreateSut(db, userId: 1);
        await sut.MarkAsSoldAsync(product.Id);

        Assert.True(db.Products.Single().IsSold);
    }
}
