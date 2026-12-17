using System.ComponentModel.DataAnnotations;

namespace BinusMarketplace.Shared;

public class LoginRequest
{
    [Required(ErrorMessage = "Username wajib diisi")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi")]
    public string Password { get; set; } = "";
}

public class RegisterRequest
{
    [Required(ErrorMessage = "Username wajib diisi")]
    [StringLength(50, ErrorMessage = "Username maksimal 50 karakter")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "First Name wajib diisi")]
    [StringLength(50, ErrorMessage = "First Name maksimal 50 karakter")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last Name wajib diisi")]
    [StringLength(50, ErrorMessage = "Last Name maksimal 50 karakter")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Password wajib diisi")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Re-type Password wajib diisi")]
    public string ConfirmPassword { get; set; } = "";

    [Required(ErrorMessage = "Tanggal lahir wajib diisi")]
    public DateOnly? BirthDate { get; set; }

    [Required(ErrorMessage = "Gender wajib diisi")]
    public string Gender { get; set; } = "";

    [Required(ErrorMessage = "Phone Number wajib diisi")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Phone Number hanya boleh berisi angka")]
    [StringLength(20, ErrorMessage = "Phone Number maksimal 20 digit")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Address wajib diisi")]
    [StringLength(255, ErrorMessage = "Address maksimal 255 karakter")]
    public string Address { get; set; } = "";
}

public record AuthResponse(
    string Token, DateTime ExpiresAt,
    int UserId, string Username, string FullName, string? PhotoUrl);
