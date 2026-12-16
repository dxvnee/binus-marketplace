using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Api.Features.Auth.DTOs;

public class RefreshRequest
{
    [Required(ErrorMessage = "Refresh token wajib diisi")]
    public string RefreshToken { get; set; } = "";
}
