using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services;

public interface IProfileService
{
    Task<Profile> GetAsync();
    Task UpdateAsync(UpdateProfileRequest request);
    Task<string> UploadPhotoAsync(UploadFile photo);
    Task ChangePasswordAsync(ChangePasswordRequest request);
}
