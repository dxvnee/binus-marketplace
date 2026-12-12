namespace BinusMarketplace.WebClient.Services.Toast;

public sealed class ToastService : IToastService
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(4);
    private readonly List<ToastMessage> _messages = [];

    public IReadOnlyList<ToastMessage> Messages => _messages;
    public event Action? Changed;

    public void Success(string text) => Show(text, ToastKind.Success);
    public void Error(string text) => Show(text, ToastKind.Error);

    public void Dismiss(Guid id)
    {
        if (_messages.RemoveAll(m => m.Id == id) > 0) Changed?.Invoke();
    }

    private void Show(string text, ToastKind kind)
    {
        var message = new ToastMessage(Guid.NewGuid(), text, kind);
        _messages.Add(message);
        Changed?.Invoke();
        _ = DismissLaterAsync(message.Id);
    }

    private async Task DismissLaterAsync(Guid id)
    {
        await Task.Delay(Lifetime);
        Dismiss(id);
    }
}
