namespace BinusMarketplace.WebClient.Helpers;

/// <summary>Waktu relatif: "just now", "2 mins ago", "1 hour ago", "2 days ago".</summary>
public static class RelativeTime
{
    public static string Format(DateTime timestamp, DateTime? now = null)
    {
        var elapsed = (now ?? DateTime.UtcNow) - timestamp.AsUtc();

        if (elapsed < TimeSpan.FromMinutes(1)) return "just now";
        if (elapsed < TimeSpan.FromHours(1)) return Unit((int)elapsed.TotalMinutes, "min");
        if (elapsed < TimeSpan.FromDays(1)) return Unit((int)elapsed.TotalHours, "hour");
        return Unit((int)elapsed.TotalDays, "day");
    }

    private static string Unit(int count, string name) => $"{count} {name}{(count == 1 ? "" : "s")} ago";
}
