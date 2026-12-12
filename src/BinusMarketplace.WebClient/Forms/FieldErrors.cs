namespace BinusMarketplace.WebClient.Forms;

/// <summary>Kumpulan pesan error per kolom, ditampilkan inline di bawah kolom terkait.</summary>
public sealed class FieldErrors
{
    private readonly Dictionary<string, string> _errors = [];

    public string? this[string field] => _errors.GetValueOrDefault(field);
    public bool IsValid => _errors.Count == 0;

    /// <summary>Menambah error; error pertama untuk satu kolom yang dipertahankan.</summary>
    public FieldErrors Add(string field, string message)
    {
        _errors.TryAdd(field, message);
        return this;
    }

    /// <summary>Menimpa / menghapus (null) error satu kolom, mis. dari respons API.</summary>
    public void Set(string field, string? message)
    {
        if (message is null) _errors.Remove(field);
        else _errors[field] = message;
    }

    public string InvalidClass(string field) => _errors.ContainsKey(field) ? "invalid" : "";
}
