using BinusMarketplace.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Tests.Support;

/// <summary>Menyediakan AppDbContext in-memory terisolasi untuk setiap test.</summary>
internal static class TestDb
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}
