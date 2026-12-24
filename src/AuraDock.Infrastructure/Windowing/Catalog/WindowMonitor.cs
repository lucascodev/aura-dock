using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Infrastructure.Windowing.Catalog;

public sealed class WindowMonitor : IWindowMonitor
{
    private const uint ForegroundChanged = 0x0003;
    private const uint MoveSizeStarted = 0x000A;
    private const uint MoveSizeEnded = 0x000B;
    private const uint MinimizeStarted = 0x0016;
    private const uint MinimizeEnded = 0x0017;
    private const uint ObjectCreated = 0x8000;
    private const uint ObjectHidden = 0x8003;
    private const uint AnyProcess = 0x0000;
    private const uint SkipOwnProcess = 0x0002;
    private const int WindowObject = 0;

    private readonly User32.WindowEventCallback callback;
    private readonly nint[] hooks;

    public WindowMonitor()
    {
        callback = OnWindowEvent;
        hooks =
        [
            Hook(ForegroundChanged, ForegroundChanged, SkipOwnProcess),
            Hook(ObjectCreated, ObjectHidden, SkipOwnProcess),
            Hook(MoveSizeStarted, MoveSizeEnded, AnyProcess),
            Hook(MinimizeStarted, MinimizeEnded, AnyProcess)
        ];
    }

    public event Action? Changed;
    public event Action<nint>? Minimizing;
    public event Action<nint>? MoveStarted;
    public event Action? MoveEnded;

    public void Dispose()
    {
        foreach (var hook in hooks) User32.UnhookWinEvent(hook);
    }

    private nint Hook(uint first, uint last, uint flags) => User32.SetWinEventHook(first, last, 0, callback, 0, 0, flags);

    private void OnWindowEvent(nint hook, uint eventType, nint window, int objectId, int childId, uint thread, uint time)
    {
        if (window == 0 || objectId != WindowObject || childId != 0) return;
        if (eventType == MoveSizeStarted) MoveStarted?.Invoke(window);
        if (eventType == MoveSizeEnded) MoveEnded?.Invoke();
        if (eventType == MinimizeStarted) Minimizing?.Invoke(window);
        Changed?.Invoke();
    }
}
