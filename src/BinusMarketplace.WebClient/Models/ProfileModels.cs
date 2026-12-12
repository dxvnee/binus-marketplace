namespace BinusMarketplace.WebClient.Models;

public record Profile(
    string Username, string FirstName, string LastName, string PhoneNumber,
    string Address, DateOnly BirthDate, string Gender, string? PhotoUrl);

public record UpdateProfileRequest(string FirstName, string? LastName, string PhoneNumber, string Address);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmNewPassword);
public record PhotoUploadResult(string PhotoUrl);
