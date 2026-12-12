namespace BinusMarketplace.WebClient.Helpers;

public static class TimeExtensions
{
    /// <summary>Waktu dari API disimpan UTC; kind-nya bisa Unspecified setelah deserialisasi.</summary>
    public static DateTime AsUtc(this DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
