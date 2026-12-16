using BinusMarketplace.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BinusMarketplace.Api.Tests.Support;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"integration-{Guid.NewGuid()}";

    public ApiFactory()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Server=in-memory;Database=Test;");
        Environment.SetEnvironmentVariable("Jwt__Key", "integration-test-secret-key-minimum-32-chars");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "BinusMarketplace");
        Environment.SetEnvironmentVariable("Jwt__Audience", "BinusMarketplaceClient");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_databaseName));
        });
    }
}
