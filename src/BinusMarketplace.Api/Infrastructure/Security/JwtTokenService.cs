using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using BinusMarketplace.Api.Data.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace BinusMarketplace.Api.Infrastructure;

public class JwtTokenService(IOptions<JwtSettings> options) : ITokenService
{
    public TokenResult Create(User user)
    {
        var s = options.Value;
        var expires = DateTime.UtcNow.AddMinutes(s.ExpireMinutes);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(s.Key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(s.Issuer, s.Audience, claims, expires: expires, signingCredentials: creds);
        return new TokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    public string CreateRefreshToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public string HashRefreshToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
