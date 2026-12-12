using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class AuthSession(ISessionStore store) : IAuthSession
{
    private bool _initialized;

    public UserSession? Current { get; private set; }
    public event Action? Changed;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        var saved = await store.LoadAsync();
        if (saved is { IsExpired: false }) Current = saved;
        else if (saved is not null) await store.ClearAsync();
    }

    public async Task SignInAsync(UserSession session)
    {
        _initialized = true;
        Current = session;
        await store.SaveAsync(session);
        Changed?.Invoke();
    }

    public async Task SignOutAsync()
    {
        _initialized = true;
        Current = null;
        await store.ClearAsync();
        Changed?.Invoke();
    }

    public async Task UpdatePhotoAsync(string? photoUrl)
    {
        if (Current is null) return;
        Current = Current with { PhotoUrl = photoUrl };
        await store.SaveAsync(Current);
        Changed?.Invoke();
    }
}
