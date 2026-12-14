using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Dtos;

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Current Password wajib diisi")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "New Password wajib diisi")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Confirm New Password wajib diisi")]
    public string ConfirmNewPassword { get; set; } = "";
}
