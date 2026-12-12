namespace BinusMarketplace.WebClient.Forms;

/// <summary>Aturan validasi kecil yang bisa dirangkai (fluent).</summary>
public static class FieldRules
{
    public static FieldErrors Require(this FieldErrors errors, string field, string? value, string label) =>
        string.IsNullOrWhiteSpace(value) ? errors.Add(field, $"{label} wajib diisi") : errors;

    public static FieldErrors Digits(this FieldErrors errors, string field, string? value, string label) =>
        !string.IsNullOrEmpty(value) && !value.All(char.IsAsciiDigit)
            ? errors.Add(field, $"{label} hanya boleh berisi angka")
            : errors;

    public static FieldErrors MaxLength(this FieldErrors errors, string field, string? value, int max, string label) =>
        value is not null && value.Length > max
            ? errors.Add(field, $"{label} maksimal {max} karakter")
            : errors;
}
