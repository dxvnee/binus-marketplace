using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Features.Products.DTOs;

public abstract class ProductFieldsRequest
{
    [Required(ErrorMessage = "Item Name wajib diisi")]
    [StringLength(AppConstants.MaxProductNameLength, ErrorMessage = "Item Name maksimal 150 karakter")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Price wajib diisi")]
    [Range(0.01, AppConstants.MaxPriceValue, ErrorMessage = "Price harus berupa angka lebih besar dari 0")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Description wajib diisi")]
    [StringLength(AppConstants.MaxDescriptionLength, ErrorMessage = "Description maksimal 2000 karakter")]
    public string Description { get; set; } = "";
}
