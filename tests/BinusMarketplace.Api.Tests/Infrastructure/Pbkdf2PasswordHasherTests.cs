using BinusMarketplace.Api.Infrastructure;

namespace BinusMarketplace.Api.Tests.Infrastructure;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_menghasilkan_format_iterations_salt_key()
    {
        var hash = _hasher.Hash("Rahasia123!");

        var parts = hash.Split('.');
        Assert.Equal(3, parts.Length);
        Assert.True(int.Parse(parts[0]) >= 100_000);
        Assert.NotEmpty(Convert.FromBase64String(parts[1]));
        Assert.NotEmpty(Convert.FromBase64String(parts[2]));
    }

    [Fact]
    public void Hash_tidak_menyimpan_password_plaintext()
    {
        var hash = _hasher.Hash("Rahasia123!");

        Assert.DoesNotContain("Rahasia123!", hash);
    }

    [Fact]
    public void Hash_password_sama_menghasilkan_hash_berbeda_karena_salt()
    {
        var a = _hasher.Hash("Rahasia123!");
        var b = _hasher.Hash("Rahasia123!");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Verify_bernilai_true_untuk_password_benar()
    {
        var hash = _hasher.Hash("Rahasia123!");

        Assert.True(_hasher.Verify("Rahasia123!", hash));
    }

    [Fact]
    public void Verify_bernilai_false_untuk_password_salah()
    {
        var hash = _hasher.Hash("Rahasia123!");

        Assert.False(_hasher.Verify("SalahBanget", hash));
    }

    [Theory]
    [InlineData("bukan-hash-valid")]
    [InlineData("100000.hanyaDuaBagian")]
    [InlineData("")]
    public void Verify_bernilai_false_untuk_hash_malformed(string malformed)
    {
        Assert.False(_hasher.Verify("apa-saja", malformed));
    }
}
