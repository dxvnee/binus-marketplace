using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class AuthSession(ISessionStore store) : IAuthSession
{
    private Task? _initialization;

    public UserSession? Current { get; private set; }
    public event Action? Changed;

    public Task InitializeAsync() => _initialization ??= LoadAsync();

    private async Task LoadAsync()
    {
        var saved = await store.LoadAsync();
        if (saved is { IsExpired: false }) Current = saved;
        else if (saved is not null) await store.ClearAsync();
    }

    public async Task SignInAsync(UserSession session)
    {
        _initialization = Task.CompletedTask;
        Current = session;
        await store.SaveAsync(session);
        Changed?.Invoke();
    }

    public async Task SignOutAsync()
    {
        _initialization = Task.CompletedTask;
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
