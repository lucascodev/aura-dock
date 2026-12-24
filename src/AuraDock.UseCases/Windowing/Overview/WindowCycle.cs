using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Overview;

public static class WindowCycle
{
    // The windows come from front to back. With the app already in use, the one at the back goes through all of them.
    public static AppWindow GetNext(IReadOnlyList<AppWindow> windows, nint active) =>
        windows.Any(window => window.Handle == active) ? windows[^1] : windows[0];
}
