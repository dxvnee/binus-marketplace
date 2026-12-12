using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.WebClient.Helpers;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Auth;

namespace BinusMarketplace.WebClient.Services.Api;

/// <summary>
/// Mengirim request ke API: menempelkan Bearer token, mengubah respons error menjadi
/// <see cref="ApiException"/>, dan mengakhiri sesi bila token ditolak (401).
/// </summary>
public sealed class ApiClient(HttpClient http, IAuthSession session) : IApiClient
{
    public Task<T> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url);

    public async Task<T> SendAsync<T>(HttpMethod method, string url, HttpContent? content = null)
    {
        using var response = await SendCoreAsync(method, url, content);
        var body = await response.Content.ReadFromJsonAsync<T>();
        return body ?? throw new ApiException((int)response.StatusCode, Messages.ServerError);
    }

    public async Task SendAsync(HttpMethod method, string url, HttpContent? content = null)
    {
        using var response = await SendCoreAsync(method, url, content);
    }

    private async Task<HttpResponseMessage> SendCoreAsync(HttpMethod method, string url, HttpContent? content)
    {
        using var request = new HttpRequestMessage(method, url) { Content = content };

        var token = session.Current?.Token;
        if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw ApiException.ConnectionLost(); // server mati, jaringan putus, atau timeout
        }

        if (response.IsSuccessStatusCode) return response;

        var error = await ReadErrorAsync(response);
        response.Dispose();

        // Token ditolak: sesi tidak berlaku lagi. Halaman terlindungi otomatis diarahkan ke login.
        if (error.Status == 401 && token is not null) await session.SignOutAsync();
        throw error;
    }

    private static async Task<ApiException> ReadErrorAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        try
        {
            var body = await response.Content.ReadFromJsonAsync<ApiError>();
            if (!string.IsNullOrWhiteSpace(body?.Message)) return new ApiException(status, body.Message);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // Body bukan JSON (mis. halaman error gateway): pakai pesan bawaan di bawah.
        }
        return new ApiException(status, DefaultMessage(status));
    }

    private static string DefaultMessage(int status) => status switch
    {
        401 => Messages.SessionExpired,
        403 => Messages.Forbidden,
        404 => Messages.NotFound,
        503 or 504 => Messages.ConnectionLost,
        _ => Messages.ServerError
    };
}
