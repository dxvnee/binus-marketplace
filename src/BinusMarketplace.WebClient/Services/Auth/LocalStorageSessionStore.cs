using System.Text.Json;
using BinusMarketplace.WebClient.Models;
using Microsoft.JSInterop;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class LocalStorageSessionStore(IJSRuntime js) : ISessionStore
{
    private const string Key = "bm.session";

    public async Task<UserSession?> LoadAsync()
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
        if (string.IsNullOrWhiteSpace(json)) return null;

        try { return JsonSerializer.Deserialize<UserSession>(json); }
        catch (JsonException) { return null; } // data rusak dianggap tidak ada sesi
    }

    public async Task SaveAsync(UserSession session) =>
        await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(session));

    public async Task ClearAsync() =>
        await js.InvokeVoidAsync("localStorage.removeItem", Key);
}
