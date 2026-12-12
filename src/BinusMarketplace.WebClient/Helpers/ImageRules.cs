using Microsoft.AspNetCore.Components.Forms;

namespace BinusMarketplace.WebClient.Helpers;

/// <summary>Validasi berkas gambar di sisi klien: hanya JPG/PNG dan batas ukuran.</summary>
public static class ImageRules
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

    /// <summary>Mengembalikan pesan error, atau null bila berkas valid.</summary>
    public static string? Validate(IBrowserFile file, long maxBytes)
    {
        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension)) return Messages.ImageFormat;
        if (file.Size > maxBytes) return $"Ukuran gambar maksimal {maxBytes / 1024 / 1024}MB";
        return null;
    }

    public static string ContentTypeOf(string fileName) =>
        Path.GetExtension(fileName).Equals(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
}
