using BinusMarketplace.WebClient.Helpers;
using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Forms;

public class RegisterForm
{
    public static readonly string[] Genders = ["Male", "Female"];

    public string Username { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Password { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
    public DateOnly? BirthDate { get; set; }
    public string Gender { get; set; } = Genders[0];
    public string PhoneNumber { get; set; } = "";
    public string Address { get; set; } = "";

    public FieldErrors Validate(DateOnly today)
    {
        var errors = new FieldErrors()
            .Require(nameof(Username), Username, "Username")
            .Require(nameof(FirstName), FirstName, "First Name")
            .Require(nameof(LastName), LastName, "Last Name")
            .Require(nameof(Password), Password, "Password")
            .Require(nameof(ConfirmPassword), ConfirmPassword, "Re-type Password")
            .Require(nameof(Gender), Gender, "Gender")
            .Require(nameof(PhoneNumber), PhoneNumber, "Phone Number")
            .Digits(nameof(PhoneNumber), PhoneNumber, "Phone Number")
            .Require(nameof(Address), Address, "Address");

        if (Password != ConfirmPassword) errors.Add(nameof(ConfirmPassword), Messages.PasswordMismatch);

        if (BirthDate is not { } birth) errors.Add(nameof(BirthDate), "Tanggal lahir wajib diisi");
        else if (birth > today) errors.Add(nameof(BirthDate), "Tanggal lahir tidak boleh di masa depan");
        else if (birth > today.AddYears(-AppRules.MinAge))
            errors.Add(nameof(BirthDate), $"Usia minimal untuk mendaftar adalah {AppRules.MinAge} tahun");

        return errors;
    }

    /// <summary>Hanya dipanggil setelah <see cref="Validate"/> lolos.</summary>
    public RegisterRequest ToRequest() => new(
        Username.Trim(), FirstName.Trim(), LastName.Trim(), Password, ConfirmPassword,
        BirthDate!.Value, Gender, PhoneNumber.Trim(), Address.Trim());
}
