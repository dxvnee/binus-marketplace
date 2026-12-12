using System.Globalization;

namespace BinusMarketplace.WebClient.Helpers;

/// <summary>Format Rupiah ala Indonesia: IDR 2.500.000 (tidak bergantung ICU/culture browser).</summary>
public static class CurrencyFormatter
{
    private static readonly NumberFormatInfo Indonesian = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ",",
        NumberGroupSizes = [3]
    };

    public static string Format(decimal amount)
    {
        var pattern = amount % 1 == 0 ? "N0" : "N2";
        return $"IDR {amount.ToString(pattern, Indonesian)}";
    }
}
