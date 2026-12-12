namespace BinusMarketplace.WebClient.Helpers;

/// <summary>Satu tempat untuk semua aturan angka (sama dengan batas di backend).</summary>
public static class AppRules
{
    public const int ProductPageSize = 4;
    public const int MaxProductImages = 10;
    public const long MaxProductImageBytes = 5 * 1024 * 1024;
    public const long MaxProfilePhotoBytes = 2 * 1024 * 1024;
    public const int MaxProductNameLength = 150;
    public const int MaxDescriptionLength = 2000;
    public const int MaxCommentLength = 500;
    public const int MinAge = 13;
    public const decimal MaxPrice = 999_999_999_999m;
    public const int PreviewSize = 160;
}
