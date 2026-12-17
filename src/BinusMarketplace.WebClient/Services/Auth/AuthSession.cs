using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class AuthSession(ISessionRefresher refresher) : IAuthSession
{
    private Task? _initialization;
    private Task<string?>? _refreshTask;

    public UserSession? Current { get; private set; }
    public event Action? Changed;

    public Task InitializeAsync() => _initialization ??= LoadAsync();

    private async Task LoadAsync()
    {
        if (await RefreshAsync() is not null) Changed?.Invoke();
    }

    public Task<string?> RefreshAsync()
    {
        if (_refreshTask is { IsCompleted: false }) return _refreshTask;

        var task = PerformRefreshAsync();
        _refreshTask = task;
        return task;
    }

    private async Task<string?> PerformRefreshAsync()
    {
        var restored = await refresher.RefreshAsync();
        if (restored is null) return null;

        Current = restored;
        Changed?.Invoke();
        return restored.Token;
    }

    public Task SignInAsync(UserSession session)
    {
        _initialization = Task.CompletedTask;
        Current = session;
        Changed?.Invoke();
        return Task.CompletedTask;
    }

    public Task SignOutAsync()
    {
        _initialization = Task.CompletedTask;
        Current = null;
        Changed?.Invoke();
        return Task.CompletedTask;
    }

    public Task UpdatePhotoAsync(string? photoUrl)
    {
        if (Current is null) return Task.CompletedTask;

        Current = Current with { PhotoUrl = photoUrl };
        Changed?.Invoke();
        return Task.CompletedTask;
    }
}
