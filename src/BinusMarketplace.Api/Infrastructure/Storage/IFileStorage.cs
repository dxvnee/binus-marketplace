namespace BinusMarketplace.Api.Infrastructure;


public interface IFileStorage
{
    Task<string> SaveAsync(IFormFile file, string folder);
    void Delete(string? relativePath);
}