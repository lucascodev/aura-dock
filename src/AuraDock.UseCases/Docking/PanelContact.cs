using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Docking;

// Tells when a window reaches the floating panel, which then goes to the edge of the screen instead of leaving a gap.
public static class PanelContact
{
    public static bool IsTouched(IReadOnlyList<AppWindow> windows, ScreenRect panel) =>
        windows.Any(window => !window.IsMinimized && AppFilter.IsApp(window) && Reaches(window.Bounds, panel));

    private static bool Reaches(ScreenRect window, ScreenRect panel) =>
        window.Bottom > panel.Top && window.Top < panel.Bottom && window.Right > panel.Left && window.Left < panel.Right;
}
