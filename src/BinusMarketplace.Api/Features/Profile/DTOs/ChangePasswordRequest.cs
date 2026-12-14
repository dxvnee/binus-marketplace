using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Features.Profile.DTOs;

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Current Password wajib diisi")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "New Password wajib diisi")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Confirm New Password wajib diisi")]
    public string ConfirmNewPassword { get; set; } = "";
}
