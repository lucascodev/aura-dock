using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing.Headers;

namespace AuraDock.Infrastructure.Windowing.Headers;

// Movement events are too frequent to follow for the whole system, so only apps with a covered header are watched.
public sealed class WindowHeaderMonitor : IWindowHeaderMonitor
{
    private const uint ForegroundChanged = 0x0003;
    private const uint ObjectDestroyed = 0x8001;
    private const uint ObjectReordered = 0x8004;
    private const uint LocationChanged = 0x800B;
    private const uint NameChanged = 0x800C;
    private const uint Cloaked = 0x8017;
    private const uint Uncloaked = 0x8018;
    private const int WindowObject = 0;

    private static readonly (uint First, uint Last)[] WatchedEvents =
        [(ObjectDestroyed, ObjectReordered), (LocationChanged, NameChanged), (Cloaked, Uncloaked)];

    private readonly User32.WindowEventCallback callback;
    private readonly nint foregroundHook;
    private readonly Dictionary<uint, nint[]> hooks = [];

    public WindowHeaderMonitor()
    {
        callback = OnWindowEvent;
        foregroundHook = User32.SetWinEventHook(ForegroundChanged, ForegroundChanged, 0, callback, 0, 0, 0);
    }

    public event Action<nint>? Changed;
    public event Action<nint>? ActiveWindowChanged;

    public void Watch(IReadOnlySet<uint> processIds)
    {
        foreach (var stale in hooks.Keys.Where(id => !processIds.Contains(id)).ToList()) Unwatch(stale);
        foreach (var processId in processIds.Where(id => !hooks.ContainsKey(id)))
        {
            hooks[processId] = [.. WatchedEvents.Select(range => User32.SetWinEventHook(range.First, range.Last, 0, callback, processId, 0, 0))];
        }
    }

    public void Dispose()
    {
        foreach (var processId in hooks.Keys.ToList()) Unwatch(processId);
        User32.UnhookWinEvent(foregroundHook);
    }

    private void Unwatch(uint processId)
    {
        foreach (var hook in hooks[processId]) User32.UnhookWinEvent(hook);
        hooks.Remove(processId);
    }

    private void OnWindowEvent(nint hook, uint eventType, nint window, int objectId, int childId, uint thread, uint time)
    {
        if (window == 0 || objectId != WindowObject || childId != 0) return;
        if (eventType == ForegroundChanged) ActiveWindowChanged?.Invoke(window);
        else Changed?.Invoke(window);
    }
}
