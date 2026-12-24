using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Automation;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Files.Progress;

namespace AuraDock.Infrastructure.Files.Progress;

// Windows keeps doing the transfers. Without any of them, this only waits for a window to be created.
public sealed class TransferMonitor : ITransferMonitor
{
    private const uint ObjectCreated = 0x8000;
    private const int WindowObject = 0;

    private readonly Action<string> log;
    private readonly User32.WindowEventCallback callback;
    // Separate, because a program that does not answer holds the reading, and the screen of Aura Dock cannot wait for it.
    private readonly Lock listAccess = new();
    private readonly Lock readingAccess = new();
    private readonly List<TransferWindow> windows = [];
    private nint hook;

    public TransferMonitor(Action<string> log)
    {
        this.log = log;
        callback = OnWindowCreated;
    }

    public event Action? Started;

    public void Start()
    {
        if (hook != 0) return;
        hook = User32.SetWinEventHook(ObjectCreated, ObjectCreated, 0, callback, 0, 0, 0);
        for (var window = FindNext(0); window != 0; window = FindNext(window)) Add(window);
    }

    public void Stop()
    {
        if (hook == 0) return;
        User32.UnhookWinEvent(hook);
        hook = 0;
        foreach (var window in GetWindows()) Remove(window);
    }

    public TransferReading Read()
    {
        lock (readingAccess)
        {
            var transfers = GetWindows().SelectMany(ReadWindow).ToList();
            return new TransferReading(transfers, GetWindows().Count == 0);
        }
    }

    public void TogglePause(string id) => Press(id, TransferParts.PauseButton);

    public void Cancel(string id) => Press(id, TransferParts.CancelButton);

    private static nint FindNext(nint previous) => User32.FindWindowExW(0, previous, TransferParts.WindowClass, null);

    private void OnWindowCreated(nint source, uint eventType, nint window, int objectId, int childId, uint thread, uint time)
    {
        if (window == 0 || objectId != WindowObject || childId != 0) return;
        var name = new StringBuilder(TransferParts.WindowClass.Length + 2);
        User32.GetClassNameW(window, name, name.Capacity);
        if (name.ToString() == TransferParts.WindowClass) Add(window);
    }

    private void Add(nint handle)
    {
        lock (listAccess)
        {
            if (windows.Any(window => window.Handle == handle)) return;
            var added = new TransferWindow(handle);
            added.Conceal();
            windows.Add(added);
        }
        Started?.Invoke();
    }

    private void Remove(TransferWindow window)
    {
        window.Release();
        lock (listAccess) windows.Remove(window);
    }

    private List<TransferWindow> GetWindows()
    {
        lock (listAccess)
        {
            windows.RemoveAll(window => !window.Exists);
            return [.. windows];
        }
    }

    private IReadOnlyList<RunningTransfer> ReadWindow(TransferWindow window)
    {
        try
        {
            return window.Read();
        }
        catch (Exception exception) when (IsFailure(exception))
        {
            // The window also closes in the middle of a reading. In any other case, the person needs to see it.
            if (!window.Exists) return [];
            log($"The transfer could not be read, and the window of Windows takes its place: {exception.Message}");
            Remove(window);
            return [];
        }
    }

    private void Press(string id, string button)
    {
        lock (readingAccess)
        {
            foreach (var window in GetWindows())
            {
                try
                {
                    if (window.TryPress(id, button)) return;
                }
                catch (Exception exception) when (IsFailure(exception))
                {
                    log($"The transfer did not answer: {exception.Message}");
                }
            }
        }
    }

    private static bool IsFailure(Exception exception) => exception is ElementNotAvailableException or ElementNotEnabledException or InvalidOperationException or COMException or TimeoutException;
}
