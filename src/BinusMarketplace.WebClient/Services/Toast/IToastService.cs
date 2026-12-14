namespace BinusMarketplace.WebClient.Services.Toast;

public enum ToastKind { Success, Error }

public record ToastMessage(Guid Id, string Text, ToastKind Kind);

public interface IToastService
{
    IReadOnlyList<ToastMessage> Messages { get; }
    event Action? Changed;

    void Success(string text);
    void Error(string text);
    void Dismiss(Guid id);
}
