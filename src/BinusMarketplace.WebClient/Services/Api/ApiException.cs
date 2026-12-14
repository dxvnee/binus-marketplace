using BinusMarketplace.WebClient.Helpers;

namespace BinusMarketplace.WebClient.Services.Api;

public class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;

    public bool IsConnectionLost => Status is 0 or 503 or 504;

    public static ApiException ConnectionLost() => new(0, Messages.ConnectionLost);
}
