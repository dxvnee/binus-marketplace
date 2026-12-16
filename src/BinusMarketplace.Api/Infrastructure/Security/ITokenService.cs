using BinusMarketplace.Api.Data.Entities;

namespace BinusMarketplace.Api.Infrastructure;

public interface ITokenService
{
    TokenResult Create(User user);
    string CreateRefreshToken();
    string HashRefreshToken(string token);
}
