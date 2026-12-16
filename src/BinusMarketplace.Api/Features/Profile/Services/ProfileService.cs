using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Profile.DTOs;

namespace BinusMarketplace.Api.Features.Profile.Services;

public class ProfileService(AppDbContext db, ICurrentUser current, IPasswordHasher hasher, IFileStorage storage) : IProfileService
{
    public async Task<ProfileDto> GetAsync()
    {
        var u = await GetUserAsync();
        return new ProfileDto(u.Username, u.FirstName, u.LastName, u.PhoneNumber, u.Address, u.BirthDate, u.Gender, u.PhotoPath);
    }

    public async Task UpdateAsync(UpdateProfileRequest r)
    {
        var user = await GetUserAsync();
        user.FirstName = r.FirstName.Trim();
        user.LastName = r.LastName?.Trim() ?? "";
        user.PhoneNumber = r.PhoneNumber.Trim();
        user.Address = r.Address.Trim();
        await db.SaveChangesAsync();
    }

    public async Task<string> UploadPhotoAsync(IFormFile file)
    {
        await ImageRules.ValidateAsync(file, AppConstants.MaxProfilePhotoBytes);
        var user = await GetUserAsync();

        var oldPath = user.PhotoPath;
        user.PhotoPath = await storage.SaveAsync(file, "profiles");
        await db.SaveChangesAsync();
        storage.Delete(oldPath);
        return user.PhotoPath;
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest r)
    {
        if (r.NewPassword != r.ConfirmNewPassword)
            throw AppException.BadRequest("Sandi baru tidak cocok");

        PasswordPolicy.Validate(r.NewPassword);

        var user = await GetUserAsync();
        if (!hasher.Verify(r.CurrentPassword, user.PasswordHash))
            throw AppException.BadRequest("Sandi saat ini salah");

        user.PasswordHash = hasher.Hash(r.NewPassword);
        await db.SaveChangesAsync();
    }

    private async Task<User> GetUserAsync() =>
        await db.Users.FirstOrDefaultAsync(u => u.Id == current.Id)
        ?? throw AppException.Unauthorized("Sesi tidak valid, silakan login kembali");
}
