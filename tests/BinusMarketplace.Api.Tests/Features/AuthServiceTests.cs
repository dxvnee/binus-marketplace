using BinusMarketplace.Api.Common;
using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Features.Auth.DTOs;
using BinusMarketplace.Api.Features.Auth.Services;
using BinusMarketplace.Api.Infrastructure;
using BinusMarketplace.Api.Tests.Support;
using Microsoft.Extensions.Options;

namespace BinusMarketplace.Api.Tests.Features;

public class AuthServiceTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    private AuthService CreateSut(AppDbContext db) =>
        new(db, _hasher, new StubTokenService(), Options.Create(new JwtSettings { RefreshTokenDays = 7 }));

    private static RegisterRequest ValidRegister(string username = "budi") => new()
    {
        Username = username,
        FirstName = "Budi",
        LastName = "Santoso",
        Password = "Rahasia123!",
        ConfirmPassword = "Rahasia123!",
        BirthDate = new DateOnly(2000, 1, 1),
        Gender = "Male",
        PhoneNumber = "081234567890",
        Address = "Jl. Contoh No. 1"
    };

    [Fact]
    public async Task Register_menyimpan_user_dengan_password_ter_hash()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);

        await sut.RegisterAsync(ValidRegister());

        var user = Assert.Single(db.Users);
        Assert.Equal("budi", user.Username);
        Assert.NotEqual("Rahasia123!", user.PasswordHash);
        Assert.True(_hasher.Verify("Rahasia123!", user.PasswordHash));
    }

    [Fact]
    public async Task Register_menolak_password_tidak_cocok()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        var request = ValidRegister();
        request.ConfirmPassword = "BedaBanget";

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.RegisterAsync(request));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Register_menolak_username_duplikat_dengan_409()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.RegisterAsync(ValidRegister()));
        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Register_menolak_gender_tidak_valid()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        var request = ValidRegister();
        request.Gender = "Lainnya";

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.RegisterAsync(request));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Register_menolak_usia_di_bawah_13_tahun()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        var request = ValidRegister();
        request.BirthDate = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-10);

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.RegisterAsync(request));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Login_mengembalikan_token_untuk_kredensial_benar()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());

        var result = await sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Rahasia123!" });

        Assert.Equal("stub-token", result.Token);
        Assert.Equal("budi", result.Username);
    }

    [Fact]
    public async Task Login_menolak_password_salah_dengan_401()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());

        var ex = await Assert.ThrowsAsync<AppException>(
            () => sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Salah" }));

        Assert.Equal(401, ex.StatusCode);
    }

    [Fact]
    public async Task Login_menolak_username_tidak_dikenal_dengan_401()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);

        var ex = await Assert.ThrowsAsync<AppException>(
            () => sut.LoginAsync(new LoginRequest { Username = "ghost", Password = "Salah" }));

        Assert.Equal(401, ex.StatusCode);
    }

    [Fact]
    public async Task Login_mengunci_akun_setelah_lima_kegagalan_dengan_429()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());
        var wrong = new LoginRequest { Username = "budi", Password = "Salah" };

        for (var i = 0; i < AppConstants.MaxFailedLogins - 1; i++)
        {
            var ex = await Assert.ThrowsAsync<AppException>(() => sut.LoginAsync(wrong));
            Assert.Equal(401, ex.StatusCode);
        }

        // Percobaan ke-5 memicu lockout.
        var locked = await Assert.ThrowsAsync<AppException>(() => sut.LoginAsync(wrong));
        Assert.Equal(429, locked.StatusCode);

        // Selama terkunci, kredensial benar pun ditolak.
        var blocked = await Assert.ThrowsAsync<AppException>(
            () => sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Rahasia123!" }));
        Assert.Equal(429, blocked.StatusCode);
    }

    [Fact]
    public async Task Login_mereset_counter_gagal_saat_berhasil()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());

        await Assert.ThrowsAsync<AppException>(
            () => sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Salah" }));

        await sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Rahasia123!" });

        Assert.Equal(0, db.Users.Single().FailedLoginCount);
        Assert.NotNull(db.Users.Single().LastActiveAt);
    }

    [Fact]
    public async Task Login_menerbitkan_refresh_token_yang_tersimpan_ter_hash()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());

        var result = await sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Rahasia123!" });

        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        var stored = Assert.Single(db.RefreshTokens);
        Assert.Equal("hash:" + result.RefreshToken, stored.TokenHash);
        Assert.NotEqual(result.RefreshToken, stored.TokenHash);
        Assert.Null(stored.RevokedAt);
    }

    [Fact]
    public async Task Refresh_merotasi_token_dan_mencabut_semua_saat_reuse_terdeteksi()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());
        var login = await sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Rahasia123!" });

        // Rotasi: token lama dicabut, token baru diterbitkan.
        var rotated = await sut.RefreshAsync(login.RefreshToken);
        Assert.NotEqual(login.RefreshToken, rotated.RefreshToken);

        // Memakai ulang token lama harus gagal dan mencabut seluruh token aktif.
        var reuse = await Assert.ThrowsAsync<AppException>(() => sut.RefreshAsync(login.RefreshToken));
        Assert.Equal(401, reuse.StatusCode);
        Assert.All(db.RefreshTokens.ToList(), t => Assert.NotNull(t.RevokedAt));

        // Token hasil rotasi pun ikut dicabut.
        var afterRevoke = await Assert.ThrowsAsync<AppException>(() => sut.RefreshAsync(rotated.RefreshToken));
        Assert.Equal(401, afterRevoke.StatusCode);
    }

    [Fact]
    public async Task Refresh_menolak_token_tidak_dikenal_dengan_401()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.RefreshAsync("token-palsu"));
        Assert.Equal(401, ex.StatusCode);
    }

    [Fact]
    public async Task Logout_mencabut_refresh_token()
    {
        await using var db = TestDb.Create();
        var sut = CreateSut(db);
        await sut.RegisterAsync(ValidRegister());
        var login = await sut.LoginAsync(new LoginRequest { Username = "budi", Password = "Rahasia123!" });

        await sut.LogoutAsync(login.RefreshToken);

        var ex = await Assert.ThrowsAsync<AppException>(() => sut.RefreshAsync(login.RefreshToken));
        Assert.Equal(401, ex.StatusCode);
    }

    private sealed class StubTokenService : ITokenService
    {
        private int _counter;

        public TokenResult Create(User user) => new("stub-token", DateTime.UtcNow.AddHours(1));

        public string CreateRefreshToken() => $"refresh-{Interlocked.Increment(ref _counter)}";

        public string HashRefreshToken(string token) => $"hash:{token}";
    }
}
