using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Overview;

public static class WindowCycle
{
    // The windows come from front to back. With the app already in use, the one at the back goes through all of them.
    public static AppWindow GetNext(IReadOnlyList<AppWindow> windows, nint active) =>
        windows.Any(window => window.Handle == active) ? windows[^1] : windows[0];

    // The order of the handles does not change when one of them comes to the front, so turning back returns to the previous one.
    public static AppWindow GetNeighbor(IReadOnlyList<AppWindow> windows, nint active, int direction)
    {
        var ordered = windows.OrderBy(window => window.Handle).ToList();
        var current = ordered.FindIndex(window => window.Handle == active);
        return current < 0 ? windows[0] : ordered[(current + direction + ordered.Count) % ordered.Count];
    }
}
