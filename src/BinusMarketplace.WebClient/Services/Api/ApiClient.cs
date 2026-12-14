using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.WebClient.Helpers;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services.Auth;

namespace BinusMarketplace.WebClient.Services.Api;

public sealed class ApiClient(HttpClient http, IAuthSession session) : IApiClient
{
    public Task<T> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url);

    public async Task<T> SendAsync<T>(HttpMethod method, string url, HttpContent? content = null)
    {
        using var response = await SendCoreAsync(method, url, content);
        return await ReadBodyAsync<T>(response);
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
            throw ApiException.ConnectionLost();
        }

        if (response.IsSuccessStatusCode) return response;

        var error = await ReadErrorAsync(response);
        response.Dispose();

        if (error.Status == 401 && token is not null) await session.SignOutAsync();
        throw error;
    }

    private static async Task<T> ReadBodyAsync<T>(HttpResponseMessage response)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<T>();
            return body ?? throw new ApiException((int)response.StatusCode, Messages.ServerError);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            throw new ApiException((int)response.StatusCode, Messages.ServerError);
        }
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
            // Body bukan JSON yang valid — abaikan dan pakai pesan default di bawah.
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
