using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BinusMarketplace.WebClient.Services.Auth;

public sealed class SessionAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));
    private readonly IAuthSession _session;

    public SessionAuthenticationStateProvider(IAuthSession session)
    {
        _session = session;
        _session.Changed += OnSessionChanged;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await _session.InitializeAsync();

        if (_session.Current is not { } user) return Anonymous;

        if (user.IsExpired && await _session.RefreshAsync() is null)
        {
            await _session.SignOutAsync();
            return Anonymous;
        }

        user = _session.Current!;
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), new Claim(ClaimTypes.Name, user.Username)],
            authenticationType: "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    private void OnSessionChanged() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    public void Dispose() => _session.Changed -= OnSessionChanged;
}
