namespace BinusMarketplace.WebClient.Forms;

public sealed class FieldErrors
{
    private readonly Dictionary<string, string> _errors = [];

    public string? this[string field] => _errors.GetValueOrDefault(field);
    public bool IsValid => _errors.Count == 0;

    public FieldErrors Add(string field, string message)
    {
        _errors.TryAdd(field, message);
        return this;
    }

    public void Set(string field, string? message)
    {
        if (message is null) _errors.Remove(field);
        else _errors[field] = message;
    }

    public string InvalidClass(string field) => _errors.ContainsKey(field) ? "invalid" : "";
}
