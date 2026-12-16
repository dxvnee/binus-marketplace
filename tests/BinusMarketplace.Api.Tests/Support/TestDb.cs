using BinusMarketplace.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Tests.Support;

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
