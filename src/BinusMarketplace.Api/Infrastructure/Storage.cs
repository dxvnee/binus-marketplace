using BinusMarketplace.Api.Common;

namespace BinusMarketplace.Api.Infrastructure;

public interface IFileStorage
{
    Task<string> SaveAsync(IFormFile file, string folder);
    void Delete(string? relativePath);
}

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

public static class ImageRules
{
    private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png" };

    public static async Task ValidateAsync(IFormFile file, long maxBytes)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Extensions.Contains(ext))
            throw AppException.BadRequest("Format gambar harus JPG atau PNG");

        if (file.Length == 0 || file.Length > maxBytes)
            throw AppException.BadRequest($"Ukuran gambar maksimal {maxBytes / 1024 / 1024}MB");

        var header = new byte[8];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header);

        var isPng = read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        var isJpg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        if (!isPng && !isJpg)
            throw AppException.BadRequest("File bukan gambar JPG/PNG yang valid");
    }
}
