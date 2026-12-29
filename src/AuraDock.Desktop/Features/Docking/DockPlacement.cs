using System.Windows;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Docking;

internal static class DockPlacement
{
    private const double LabelRoom = 60;
    private const double SideLabelRoom = 240;

    public static Rect GetWindowBounds(ShellTheme theme)
    {
        var width = PrimaryScreen.Width;
        var height = PrimaryScreen.Height;
        var dock = theme.Dock;
        var depth = dock.EffectiveMagnifiedSize + dock.EdgeDistance + theme.Animation.BounceHeight + 18;

        if (dock.Position == DockPosition.Bottom)
        {
            var windowHeight = depth + LabelRoom;
            return new Rect(0, height - windowHeight, width, windowHeight);
        }

        var windowWidth = depth + SideLabelRoom;
        var left = dock.Position == DockPosition.Left ? 0 : width - windowWidth;
        return new Rect(left, theme.BarRoom, windowWidth, height - theme.BarRoom);
    }

    public static Rect GetGlassRegion(ShellTheme theme)
    {
        var window = GetWindowBounds(theme);
        var dock = theme.Dock;
        return dock.Position switch
        {
            DockPosition.Left => new Rect(dock.EdgeDistance, window.Y, dock.Thickness, window.Height),
            DockPosition.Right => new Rect(window.Right - dock.EdgeDistance - dock.Thickness, window.Y, dock.Thickness, window.Height),
            _ => new Rect(theme.HasPanel ? dock.EdgeDistance : 0, window.Bottom - dock.EdgeDistance - dock.Thickness, window.Width - (theme.HasPanel ? 2 * dock.EdgeDistance : 0), dock.Thickness)
        };
    }

    // The panel goes to the edge when a window comes near, so its distance from the edge is not taken from the windows.
    public static double GetReservedThickness(ShellTheme theme)
    {
        if (theme.Dock.AutoHide) return 0;
        return theme.Dock.Thickness + (theme.HasPanel ? 0 : 2 * theme.Dock.EdgeDistance);
    }
}
