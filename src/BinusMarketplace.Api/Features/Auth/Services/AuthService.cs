using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Auth.DTOs;

namespace BinusMarketplace.Api.Features.Auth.Services;

public class AuthService(AppDbContext db, IPasswordHasher hasher, ITokenService tokens) : IAuthService
{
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
