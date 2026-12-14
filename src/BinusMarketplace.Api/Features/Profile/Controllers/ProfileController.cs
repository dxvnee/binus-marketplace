using BinusMarketplace.Api.Features.Profile.DTOs;
using BinusMarketplace.Api.Features.Profile.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Features.Profile.Controllers;

[ApiController]
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{v:apiVersion}/profile")]
public class ProfileController(IProfileService profile) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get() => Ok(await profile.GetAsync());

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileRequest request)
    {
        await profile.UpdateAsync(request);
        return NoContent();
    }

    [HttpPost("photo")]
    public async Task<IActionResult> UploadPhoto(IFormFile file) =>
        Ok(new { photoUrl = await profile.UploadPhotoAsync(file) });

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        await profile.ChangePasswordAsync(request);
        return NoContent();
    }
}
