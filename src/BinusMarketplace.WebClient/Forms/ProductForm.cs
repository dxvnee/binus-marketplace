using System.Globalization;
using BinusMarketplace.WebClient.Helpers;
using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Forms;

public class ProductForm
{
    public const string PhotosField = "Photos";

    public string Name { get; set; } = "";
    public string PriceText { get; set; } = "";
    public string Description { get; set; } = "";

    public static ProductForm From(ProductDetail product) => new()
    {
        Name = product.Name,
        PriceText = decimal.Truncate(product.Price).ToString(CultureInfo.InvariantCulture),
        Description = product.Description
    };

    public FieldErrors Validate(int photoCount)
    {
        var errors = new FieldErrors()
            .Require(nameof(Name), Name, "Item Name")
            .MaxLength(nameof(Name), Name, AppConstants.MaxProductNameLength, "Item Name")
            .Require(nameof(Description), Description, "Description")
            .MaxLength(nameof(Description), Description, AppConstants.MaxDescriptionLength, "Description");

        ValidatePrice(errors);

        if (photoCount < 1) errors.Add(PhotosField, "Minimal 1 foto");
        else if (photoCount > AppConstants.MaxProductImages) errors.Add(PhotosField, $"Maksimal {AppConstants.MaxProductImages} foto");

        return errors;
    }

    public ProductInput ToInput() => new(
        Name.Trim(), decimal.Parse(PriceText, CultureInfo.InvariantCulture), Description.Trim());

    private void ValidatePrice(FieldErrors errors)
    {
        var field = nameof(PriceText);
        if (string.IsNullOrWhiteSpace(PriceText)) { errors.Add(field, "Price wajib diisi"); return; }
        if (!PriceText.All(char.IsAsciiDigit)) { errors.Add(field, "Price hanya boleh berisi angka (tanpa titik atau koma)"); return; }

        if (!decimal.TryParse(PriceText, NumberStyles.None, CultureInfo.InvariantCulture, out var price) || price > AppConstants.MaxPrice)
            errors.Add(field, "Price terlalu besar");
        else if (price <= 0)
            errors.Add(field, "Price harus lebih besar dari 0");
    }
}
