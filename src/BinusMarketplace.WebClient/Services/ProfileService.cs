using System.Net.Http.Headers;
using System.Net.Http.Json;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Api;

namespace BinusMarketplace.WebClient.Services;

public sealed class ProfileService(IApiClient api) : IProfileService
{
    private const string Base = "api/v1/profile";

    public Task<Profile> GetAsync() => api.GetAsync<Profile>(Base);

    public Task UpdateAsync(UpdateProfileRequest request) =>
        api.SendAsync(HttpMethod.Put, Base, JsonContent.Create(request));

    public async Task<string> UploadPhotoAsync(UploadFile photo)
    {
        var part = new ByteArrayContent(photo.Content);
        part.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
        var form = new MultipartFormDataContent { { part, "file", photo.FileName } };

        var result = await api.SendAsync<PhotoUploadResult>(HttpMethod.Post, $"{Base}/photo", form);
        return result.PhotoUrl;
    }

    public Task ChangePasswordAsync(ChangePasswordRequest request) =>
        api.SendAsync(HttpMethod.Put, $"{Base}/password", JsonContent.Create(request));
}
