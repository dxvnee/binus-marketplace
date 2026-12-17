using BinusMarketplace.WebClient.Helpers;
using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Forms;

public class ProfileForm
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Address { get; set; } = "";

    public static ProfileForm From(Profile profile) => new()
    {
        FirstName = profile.FirstName, LastName = profile.LastName,
        PhoneNumber = profile.PhoneNumber, Address = profile.Address
    };

    public FieldErrors Validate() => new FieldErrors()
        .Require(nameof(FirstName), FirstName, "First Name")
        .Require(nameof(PhoneNumber), PhoneNumber, "Phone Number")
        .Digits(nameof(PhoneNumber), PhoneNumber, "Phone Number")
        .Require(nameof(Address), Address, "Address");

    public UpdateProfileRequest ToRequest() => new()
    {
        FirstName = FirstName.Trim(),
        LastName = string.IsNullOrWhiteSpace(LastName) ? null : LastName.Trim(),
        PhoneNumber = PhoneNumber.Trim(),
        Address = Address.Trim()
    };
}

public class PasswordForm
{
    public string CurrentPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmNewPassword { get; set; } = "";

    public FieldErrors Validate()
    {
        var errors = new FieldErrors()
            .Require(nameof(CurrentPassword), CurrentPassword, "Current Password")
            .Require(nameof(NewPassword), NewPassword, "New Password")
            .Require(nameof(ConfirmNewPassword), ConfirmNewPassword, "Confirm New Password");

        if (NewPassword != ConfirmNewPassword) errors.Add(nameof(ConfirmNewPassword), Messages.NewPasswordMismatch);
        return errors;
    }

    public ChangePasswordRequest ToRequest() => new()
    {
        CurrentPassword = CurrentPassword,
        NewPassword = NewPassword,
        ConfirmNewPassword = ConfirmNewPassword
    };
}
