namespace BinusMarketplace.Shared;

public static class AppConstants
{
    public const int MaxSearchResults = 30;
    public const int DefaultPageSize = 4;
    public const int ProductPageSize = DefaultPageSize;
    public const int MaxPageSize = 30;

    public const int MaxProductImages = 10;
    public const long MaxProductImageBytes = 5 * 1024 * 1024;
    public const long MaxProfilePhotoBytes = 2 * 1024 * 1024;
    public const long MaxUploadRequestBytes = MaxProductImages * MaxProductImageBytes + 5 * 1024 * 1024;
    public const int PreviewSize = 160;

    public const int MaxProductNameLength = 150;
    public const int MaxDescriptionLength = 2000;
    public const decimal MaxPrice = 999_999_999_999m;
    public const double MaxPriceValue = 999_999_999_999d;

    public const int MaxCommentLength = 500;

    public const int MinAge = 13;
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 128;
    public const int MaxFailedLogins = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);
    public static readonly string[] Genders = { "Male", "Female" };
}
