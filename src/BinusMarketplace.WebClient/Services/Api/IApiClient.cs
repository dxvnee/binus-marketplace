namespace BinusMarketplace.WebClient.Services.Api;


public interface IApiClient
{
    Task<T> GetAsync<T>(string url);
    Task<T> SendAsync<T>(HttpMethod method, string url, HttpContent? content = null);
    Task SendAsync(HttpMethod method, string url, HttpContent? content = null);
}
