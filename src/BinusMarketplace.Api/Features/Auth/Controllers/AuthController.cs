using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BinusMarketplace.Api.Features.Auth.Controllers;

[ApiController]
[AllowAnonymous]
[ApiVersion("1.0")]
[Route("api/v{v:apiVersion}/auth")]
public class AuthController(
    IAuthService auth,
    IOptions<AuthCookieSettings> cookieSettings,
    IOptions<JwtSettings> jwtSettings) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        await auth.RegisterAsync(request);
        return Ok(new { message = "Registrasi berhasil!" });
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await auth.LoginAsync(request);
        IssueRefreshCookie(result.RefreshToken);
        return Ok(result.Response);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh()
    {
        var token = RefreshTokenCookie.Read(Request)
            ?? throw AppException.Unauthorized("Refresh token tidak ditemukan, silakan login kembali");

        var result = await auth.RefreshAsync(token);
        IssueRefreshCookie(result.RefreshToken);
        return Ok(result.Response);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        if (RefreshTokenCookie.Read(Request) is { } token) await auth.LogoutAsync(token);

        RefreshTokenCookie.Delete(Response, cookieSettings.Value);
        return NoContent();
    }

    private void IssueRefreshCookie(string refreshToken) =>
        RefreshTokenCookie.Append(
            Response,
            cookieSettings.Value,
            refreshToken,
            DateTimeOffset.UtcNow.AddDays(jwtSettings.Value.RefreshTokenDays));
}
