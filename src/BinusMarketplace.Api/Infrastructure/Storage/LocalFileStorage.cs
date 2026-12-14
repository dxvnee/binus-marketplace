namespace BinusMarketplace.Api.Infrastructure;


public class LocalFileStorage(IWebHostEnvironment env) : IFileStorage
{
    private string WebRoot => env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
    private string UploadRoot => Path.GetFullPath(Path.Combine(WebRoot, "uploads"));

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var name = $"{Guid.NewGuid():N}{ext}";
        var dir = Path.Combine(UploadRoot, folder);
        Directory.CreateDirectory(dir);

        await using var stream = File.Create(Path.Combine(dir, name));
        await file.CopyToAsync(stream);
        return $"/uploads/{folder}/{name}";
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/")) return;
        var full = Path.GetFullPath(Path.Combine(WebRoot, relativePath.TrimStart('/')));
        if (full.StartsWith(UploadRoot) && File.Exists(full)) File.Delete(full);
    }
}
