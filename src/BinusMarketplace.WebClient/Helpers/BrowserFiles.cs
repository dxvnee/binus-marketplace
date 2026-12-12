using BinusMarketplace.WebClient.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BinusMarketplace.WebClient.Helpers;

/// <summary>Membaca IBrowserFile menjadi data yang siap diunggah / ditampilkan.</summary>
public static class BrowserFiles
{
    public static async Task<UploadFile> ReadAsync(IBrowserFile file, long maxBytes)
    {
        await using var stream = file.OpenReadStream(maxBytes);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);
        return new UploadFile(file.Name, ImageRules.ContentTypeOf(file.Name), buffer.ToArray());
    }

    /// <summary>Thumbnail kecil (data URL) untuk pratinjau. Null bila gagal; pratinjau hanya pemanis.</summary>
    public static async Task<string?> PreviewAsync(IBrowserFile file)
    {
        try
        {
            var type = ImageRules.ContentTypeOf(file.Name);
            var small = await file.RequestImageFileAsync(type, AppRules.PreviewSize, AppRules.PreviewSize);
            var upload = await ReadAsync(small, AppRules.MaxProductImageBytes);
            return $"data:{type};base64,{Convert.ToBase64String(upload.Content)}";
        }
        catch (Exception)
        {
            return null;
        }
    }
}
