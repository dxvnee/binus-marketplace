using BinusMarketplace.Api.Data.Entities;

namespace BinusMarketplace.Api.Common;

public static class UserExtensions
{
    public static string DisplayName(this User user) => $"{user.FirstName} {user.LastName}".Trim();
}
