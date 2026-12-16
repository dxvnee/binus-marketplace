namespace BinusMarketplace.Api.Common;

public static class PasswordPolicy
{
    public static void Validate(string password)
    {
        if (password.Length < AppConstants.MinPasswordLength || password.Length > AppConstants.MaxPasswordLength)
            throw AppException.BadRequest(
                $"Kata sandi harus {AppConstants.MinPasswordLength}-{AppConstants.MaxPasswordLength} karakter");
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            throw AppException.BadRequest("Kata sandi harus mengandung huruf dan angka");
    }
}
