using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.Api.Features.Auth.DTOs;
using BinusMarketplace.Api.Tests.Support;

namespace BinusMarketplace.Api.Tests.Integration;

public class AuthAndProductFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private static RegisterRequest NewRegister(string username) => new()
    {
        Username = username,
        FirstName = "Test",
        LastName = "User",
        Password = "Rahasia123!",
        ConfirmPassword = "Rahasia123!",
        BirthDate = new DateOnly(2000, 1, 1),
        Gender = "Male",
        PhoneNumber = "081200000000",
        Address = "Jl. Testing No. 1"
    };

    [Fact]
    public async Task Alur_lengkap_register_login_dan_buat_produk()
    {
        var client = factory.CreateClient();
        var username = $"user_{Guid.NewGuid():N}"[..20];

        // 1) Register
        var register = await client.PostAsJsonAsync("/api/v1/auth/register", NewRegister(username));
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);

        // 2) Login
        var login = await client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest { Username = username, Password = "Rahasia123!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var auth = await login.Content.ReadFromJsonAsync<AuthResponse>(Json);
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.Token));

        // 3) Akses endpoint terproteksi
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        var profile = await client.GetAsync("/api/v1/profile");
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);

        // 4) Buat produk dengan satu gambar PNG valid (magic bytes).
        using var form = new MultipartFormDataContent
        {
            { new StringContent("Raket Test"), "Name" },
            { new StringContent("150000"), "Price" },
            { new StringContent("Deskripsi produk untuk pengujian."), "Description" }
        };
        var image = new ByteArrayContent(MinimalPng);
        image.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(image, "Images", "foto.png");

        var created = await client.PostAsync("/api/v1/products", form);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        // 5) Produk baru muncul di "My Listings"
        var mine = await client.GetFromJsonAsync<PagedResponse>("/api/v1/products/mine", Json);
        Assert.NotNull(mine);
        Assert.Contains(mine!.Items, i => i.Name == "Raket Test");
    }

    [Fact]
    public async Task Endpoint_terproteksi_menolak_tanpa_token_dengan_401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/products/mine");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_dengan_username_duplikat_menghasilkan_409()
    {
        var client = factory.CreateClient();
        var username = $"dup_{Guid.NewGuid():N}"[..20];

        var first = await client.PostAsJsonAsync("/api/v1/auth/register", NewRegister(username));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var second = await client.PostAsJsonAsync("/api/v1/auth/register", NewRegister(username));
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Register_tanpa_body_valid_menghasilkan_400()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", new RegisterRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Signature PNG minimal: cukup untuk lolos validasi magic-byte.
    private static byte[] MinimalPng =>
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52
    ];

    private sealed record PagedResponse(List<ProductItem> Items);
    private sealed record ProductItem(int Id, string Name, decimal Price);
}
