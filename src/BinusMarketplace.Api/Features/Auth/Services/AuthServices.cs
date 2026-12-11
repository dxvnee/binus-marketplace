using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BinusMarketplace.Api.Features.Auth.Services;

public class AuthService(AppDbContext db, IPasswordHasher hasher, ITokenService tokens) : IAuthService
{
    private const string InvalidCredentials = "Username atau password salah";
    private const string TooMany = "Terlalu banyak percobaan, coba lagi nanti";

    public async Task RegisterAsync(RegisterRequest r)
    {
        var username = r.Username.Trim();

        if (r.Password != r.ConfirmPassword)
            throw AppException.BadRequest("Kata sandi tidak cocok");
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
        catch (DbUpdateException) // race condition pada unique index Username
        {
            throw AppException.Conflict("Username telah digunakan, silakan pilih yang lain");
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest r)
    {
        var username = r.Username.Trim();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username)
                   ?? throw AppException.Unauthorized(InvalidCredentials);

        var now = DateTime.UtcNow;
        if (user.LockoutEnd > now) throw AppException.TooManyRequests(TooMany);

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
            throw locked ? AppException.TooManyRequests(TooMany) : AppException.Unauthorized(InvalidCredentials);
        }

        user.FailedLoginCount = 0;
        user.LockoutEnd = null;
        user.LastActiveAt = now;
        await db.SaveChangesAsync();

        var token = tokens.Create(user);
        return new AuthResponse(token.Token, token.ExpiresAt, user.Id, user.Username, user.DisplayName(), user.PhotoPath);
    }

    private static void ValidateBirthDate(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (birthDate > today)
            throw AppException.BadRequest("Tanggal lahir tidak boleh di masa depan");
        if (birthDate > today.AddYears(-AppConstants.MinAge))
            throw AppException.BadRequest($"Usia minimal untuk mendaftar adalah {AppConstants.MinAge} tahun");
    }
}
