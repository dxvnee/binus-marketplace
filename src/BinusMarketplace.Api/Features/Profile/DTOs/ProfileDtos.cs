using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Dtos;

public record ProfileDto(
    string Username, string FirstName, string LastName, string PhoneNumber,
    string Address, DateOnly BirthDate, string Gender, string? PhotoUrl);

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

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Current Password wajib diisi")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "New Password wajib diisi")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Confirm New Password wajib diisi")]
    public string ConfirmNewPassword { get; set; } = "";
}
