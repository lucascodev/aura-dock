using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;

namespace AuraDock.UseCases.Windowing.Placement;

public sealed class ClearDockSide(IWindowPlacement placement)
{
    // Maximized windows keep their borders a little outside the free area.
    private const double FrameLength = 16;

    public void Execute(IReadOnlyList<AppWindow> windows, DockPosition position, double thickness, double screenWidth, double screenHeight)
    {
        if (thickness <= 0) return;
        foreach (var window in windows.Where(window => !window.IsMinimized && !window.IsFullscreen && AppFilter.IsApp(window)))
        {
            var canResize = placement.CanResize(window.Handle);
            var place = position switch
            {
                DockPosition.Left => SideClearance.FromLeft(window.Bounds, thickness, canResize),
                DockPosition.Right => SideClearance.FromRight(window.Bounds, screenWidth - thickness, canResize),
                _ => SideClearance.FromBottom(window.Bounds, screenHeight - thickness, screenHeight, canResize)
            };
            if (place is not { } bounds || (window.IsMaximized && IsFrameOnly(window.Bounds, position, thickness, screenWidth, screenHeight))) continue;
            // A maximized window that missed the change of the free area takes it when it is maximized again.
            placement.Place(window.Handle, bounds);
            if (window.IsMaximized) placement.Maximize(window.Handle);
        }
    }

    private static bool IsFrameOnly(ScreenRect bounds, DockPosition position, double thickness, double screenWidth, double screenHeight) => position switch
    {
        DockPosition.Left => bounds.Left >= thickness - FrameLength,
        DockPosition.Right => bounds.Right <= screenWidth - thickness + FrameLength,
        _ => bounds.Bottom <= screenHeight - thickness + FrameLength
    };
}
