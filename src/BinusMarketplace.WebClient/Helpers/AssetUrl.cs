using BinusMarketplace.WebClient.Services.Api;

namespace BinusMarketplace.WebClient.Helpers;

/// <summary>API mengirim path relatif (/uploads/...); client menambahkan base URL API.</summary>
public sealed class AssetUrl(ApiOptions options)
{
    private static readonly string[] AbsolutePrefixes = ["http://", "https://", "data:", "blob:"];

    public string Resolve(string path) =>
        AbsolutePrefixes.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase))
            ? path
            : $"{options.BaseUrl.TrimEnd('/')}/{path.TrimStart('/')}";
}
