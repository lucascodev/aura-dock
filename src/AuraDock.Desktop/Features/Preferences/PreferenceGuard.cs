using System.ComponentModel;
using System.Windows;

namespace AuraDock.Desktop.Features.Preferences;

internal static class PreferenceGuard
{
    private const int CancelledByUser = 1223;

    public static Action<string>? Report { get; set; }

    public static async Task<bool> TryAsync(Func<Task> action, DependencyObject source)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            if (exception is Win32Exception { NativeErrorCode: CancelledByUser }) return false;
            Report?.Invoke($"Configurações: {exception}");
            var message = $"O Windows não aceitou esta mudança.\n\n{exception.Message}";
            if (Window.GetWindow(source) is { } owner) MessageBox.Show(owner, message, "Configurações");
            else MessageBox.Show(message, "Configurações");
            return false;
        }
    }

    // Windows answers in many ways, and none of them is a reason to close the dock. Giving up a search is not a failure.
    public static bool IsExpected(Exception exception) => exception is not (OperationCanceledException or OutOfMemoryException);
}
