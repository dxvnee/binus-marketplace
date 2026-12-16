using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Auth.DTOs;
using Microsoft.Extensions.Options;

namespace BinusMarketplace.Api.Features.Auth.Services;

public class AuthService(
    AppDbContext db,
    IPasswordHasher hasher,
    ITokenService tokens,
    IOptions<JwtSettings> options) : IAuthService
{
    public async Task RegisterAsync(RegisterRequest r)
    {
        var username = r.Username.Trim();

        if (r.Password != r.ConfirmPassword)
            throw AppException.BadRequest("Kata sandi tidak cocok");
        PasswordPolicy.Validate(r.Password);
        if (!AppConstants.Genders.Contains(r.Gender))
            throw AppException.BadRequest("Gender tidak valid");

        ValidateBirthDate(r.BirthDate!.Value);

        if (await db.Users.AnyAsync(u => u.Username == username))
            throw AppException.Conflict("Username telah digunakan, silakan pilih yang lain");

        db.Users.Add(new User
        {
            Username = username,
            PasswordHash = hasher.Hash(r.Password),
            FirstName = r.FirstName.Trim(),
            LastName = r.LastName.Trim(),
            BirthDate = r.BirthDate.Value,
            Gender = r.Gender,
            PhoneNumber = r.PhoneNumber.Trim(),
            Address = r.Address.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            throw AppException.Conflict("Username telah digunakan, silakan pilih yang lain");
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest r)
    {
        var username = r.Username.Trim();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username)
            ?? throw AppException.Unauthorized("Username atau password salah");

        var now = DateTime.UtcNow;
        if (user.LockoutEnd > now) throw AppException.TooManyRequests("Terlalu banyak percobaan, coba lagi nanti");

        if (!hasher.Verify(r.Password, user.PasswordHash))
        {
            user.FailedLoginCount++;
            var locked = user.FailedLoginCount >= AppConstants.MaxFailedLogins;
            if (locked)
            {
                user.LockoutEnd = now + AppConstants.LockoutDuration;
                user.FailedLoginCount = 0;
            }
            await db.SaveChangesAsync();
            throw locked ? AppException.TooManyRequests("Terlalu banyak percobaan, coba lagi nanti") : AppException.Unauthorized("Username atau password salah");
        }

        user.FailedLoginCount = 0;
        user.LockoutEnd = null;
        user.LastActiveAt = now;
        await db.SaveChangesAsync();

        return await IssueAsync(user);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var hash = tokens.HashRefreshToken(refreshToken);
        var stored = await db.RefreshTokens.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash)
            ?? throw AppException.Unauthorized("Refresh token tidak valid");

        if (stored.RevokedAt is not null)
        {
            await RevokeAllAsync(stored.UserId);
            throw AppException.Unauthorized("Refresh token tidak valid");
        }
        if (stored.ExpiresAt <= DateTime.UtcNow)
            throw AppException.Unauthorized("Refresh token kedaluwarsa");

        var rotated = tokens.CreateRefreshToken();
        stored.RevokedAt = DateTime.UtcNow;
        stored.ReplacedByTokenHash = tokens.HashRefreshToken(rotated);

        var user = stored.User;
        var access = tokens.Create(user);
        db.RefreshTokens.Add(BuildRefreshToken(user.Id, rotated));
        await db.SaveChangesAsync();

        return BuildResponse(access, rotated, user);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var hash = tokens.HashRefreshToken(refreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        if (stored is null || stored.RevokedAt is not null) return;

        stored.RevokedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    private async Task<AuthResponse> IssueAsync(User user)
    {
        var access = tokens.Create(user);
        var refresh = tokens.CreateRefreshToken();
        db.RefreshTokens.Add(BuildRefreshToken(user.Id, refresh));
        await db.SaveChangesAsync();
        return BuildResponse(access, refresh, user);
    }

    private async Task RevokeAllAsync(int userId)
    {
        var active = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();
        var now = DateTime.UtcNow;
        foreach (var token in active) token.RevokedAt = now;
        await db.SaveChangesAsync();
    }

    private RefreshToken BuildRefreshToken(int userId, string rawToken) => new()
    {
        UserId = userId,
        TokenHash = tokens.HashRefreshToken(rawToken),
        CreatedAt = DateTime.UtcNow,
        ExpiresAt = DateTime.UtcNow.AddDays(options.Value.RefreshTokenDays)
    };

    private static AuthResponse BuildResponse(TokenResult access, string refresh, User user) =>
        new(access.Token, access.ExpiresAt, refresh, user.Id, user.Username, user.DisplayName(), user.PhotoPath);

    private static void ValidateBirthDate(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (birthDate > today)
            throw AppException.BadRequest("Tanggal lahir tidak boleh di masa depan");
        if (birthDate > today.AddYears(-AppConstants.MinAge))
            throw AppException.BadRequest($"Usia minimal untuk mendaftar adalah {AppConstants.MinAge} tahun");
    }
}
