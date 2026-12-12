using BinusMarketplace.WebClient.Helpers;

namespace BinusMarketplace.WebClient.Services.Api;

/// <summary>Error dari API (atau gagal terhubung). Status 0 berarti server tidak terjangkau.</summary>
public class ApiException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;

    /// <summary>Koneksi putus / timeout / gateway error (503, 504).</summary>
    public bool IsConnectionLost => Status is 0 or 503 or 504;

    public static ApiException ConnectionLost() => new(0, Messages.ConnectionLost);
}
