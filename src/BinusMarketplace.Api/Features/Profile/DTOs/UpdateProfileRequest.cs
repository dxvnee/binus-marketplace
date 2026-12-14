using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Features.Profile.DTOs;

public class UpdateProfileRequest
{
    [Required(ErrorMessage = "First Name wajib diisi")]
    [StringLength(50, ErrorMessage = "First Name maksimal 50 karakter")]
    public string FirstName { get; set; } = "";

    [StringLength(50, ErrorMessage = "Last Name maksimal 50 karakter")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Phone Number wajib diisi")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Phone Number hanya boleh berisi angka")]
    [StringLength(20, ErrorMessage = "Phone Number maksimal 20 digit")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Address wajib diisi")]
    [StringLength(255, ErrorMessage = "Address maksimal 255 karakter")]
    public string Address { get; set; } = "";
}
