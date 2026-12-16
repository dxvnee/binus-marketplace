﻿﻿using BinusMarketplace.Api.Features.Profile.DTOs;

namespace BinusMarketplace.Api.Features.Profile.Services;

public interface IProfileService
{
    Task<ProfileDto> GetAsync();
    Task UpdateAsync(UpdateProfileRequest request);
    Task<string> UploadPhotoAsync(IFormFile file);
    Task ChangePasswordAsync(ChangePasswordRequest request);
}