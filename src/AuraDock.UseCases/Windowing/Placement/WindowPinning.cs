using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Placement;

public sealed class WindowPinning(IWindowLayers layers)
{
    private readonly HashSet<nint> pinnedByUser = [];

    public void Toggle(AppWindow window)
    {
        if (window.IsPinned)
        {
            pinnedByUser.Remove(window.Handle);
            layers.Unpin(window);
            return;
        }
        pinnedByUser.Add(window.Handle);
        layers.Pin(window);
    }

    // Some apps stay above every other window without being asked, and then no other app can come forward.
    public IReadOnlyList<AppWindow> ReleaseStuck(IReadOnlyList<AppWindow> windows, IReadOnlyList<string> apps)
    {
        pinnedByUser.IntersectWith(windows.Select(window => window.Handle));
        return windows
            .Where(window => window is { IsPinned: true, IsFullscreen: false } && !pinnedByUser.Contains(window.Handle))
            .Where(window => apps.Contains(window.ProcessName, StringComparer.OrdinalIgnoreCase))
            .Where(layers.Unpin)
            .ToList();
    }
}
