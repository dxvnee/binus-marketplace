using System.Security.Claims;

namespace BinusMarketplace.Api.Infrastructure;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public int Id => int.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id
        : throw AppException.Unauthorized("Sesi tidak valid, silakan login kembali");
}
