using BinusMarketplace.WebClient.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BinusMarketplace.WebClient.Helpers;

public static class BrowserFiles
{
    public static async Task<UploadFile> ReadAsync(IBrowserFile file, long maxBytes)
    {
        await using var stream = file.OpenReadStream(maxBytes);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);
        return new UploadFile(file.Name, ImageRules.ContentTypeOf(file.Name), buffer.ToArray());
    }

    public static async Task<string?> PreviewAsync(IBrowserFile file, ILogger logger)
    {
        try
        {
            var type = ImageRules.ContentTypeOf(file.Name);
            var small = await file.RequestImageFileAsync(type, AppConstants.PreviewSize, AppConstants.PreviewSize);
            var upload = await ReadAsync(small, AppConstants.MaxProductImageBytes);
            return $"data:{type};base64,{Convert.ToBase64String(upload.Content)}";
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Gagal membuat pratinjau untuk {FileName}", file.Name);
            return null;
        }
    }

    public static (IReadOnlyList<IBrowserFile> Files, string? Error) Validate(
        InputFileChangeEventArgs e, int existingCount, int maxCount, long maxBytes)
    {
        if (existingCount + e.FileCount > maxCount) return ([], $"Maksimal {maxCount} foto");

        var files = e.GetMultipleFiles(e.FileCount);
        var error = files.Select(f => ImageRules.Validate(f, maxBytes)).FirstOrDefault(p => p is not null);
        return error is null ? (files, null) : ([], error);
    }
}
