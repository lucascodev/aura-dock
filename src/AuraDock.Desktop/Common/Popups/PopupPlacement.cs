using System.Windows;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming.Docking;

namespace AuraDock.Desktop.Common.Popups;

internal static class PopupPlacement
{
    private const double Gap = 6;
    private const double ScreenMargin = 8;

    public static Func<Size, Point> Below(FrameworkElement anchor)
    {
        var bounds = GetScreenBounds(anchor);
        return size => Clamp(new Point(bounds.Left - PopupSurface.ShadowRoom, bounds.Bottom + Gap - PopupSurface.ShadowRoom), size);
    }

    // For what is in the panel at the bottom of the screen.
    public static Func<Size, Point> Above(FrameworkElement anchor)
    {
        var bounds = GetScreenBounds(anchor);
        return size => Clamp(new Point(bounds.Left - PopupSurface.ShadowRoom, GetWindowTop(anchor) - Gap - size.Height + PopupSurface.ShadowRoom), size);
    }

    public static Func<Size, Point> CenteredBelow(FrameworkElement anchor)
    {
        var bounds = GetScreenBounds(anchor);
        return size => Clamp(new Point(bounds.Left + ((bounds.Width - size.Width) / 2), bounds.Bottom + Gap - PopupSurface.ShadowRoom), size);
    }

    public static Func<Size, Point> BesideDock(FrameworkElement anchor, DockPosition position)
    {
        var bounds = GetScreenBounds(anchor);
        const double distance = Gap * 2;
        return size => Clamp(position switch
        {
            DockPosition.Left => new Point(bounds.Right + distance - PopupSurface.ShadowRoom, bounds.Top - PopupSurface.ShadowRoom),
            DockPosition.Right => new Point(bounds.Left - distance - size.Width + PopupSurface.ShadowRoom, bounds.Top - PopupSurface.ShadowRoom),
            _ => new Point(bounds.Left + ((bounds.Width - size.Width) / 2), bounds.Top - distance - size.Height + PopupSurface.ShadowRoom)
        }, size);
    }

    public static Func<Size, Point> At(Point point) =>
        size => Clamp(new Point(point.X - PopupSurface.ShadowRoom, point.Y - PopupSurface.ShadowRoom), size);

    private static double GetWindowTop(FrameworkElement anchor) => Window.GetWindow(anchor)!.Top;

    private static Rect GetScreenBounds(FrameworkElement anchor)
    {
        var window = Window.GetWindow(anchor)!;
        var origin = anchor.TranslatePoint(new Point(), window);
        return new Rect(window.Left + origin.X, window.Top + origin.Y, anchor.ActualWidth, anchor.ActualHeight);
    }

    private static Point Clamp(Point point, Size size)
    {
        var minimum = ScreenMargin - PopupSurface.ShadowRoom;
        var maximumX = PrimaryScreen.Width - size.Width - minimum;
        var maximumY = PrimaryScreen.Height - size.Height - minimum;
        return new Point(
            Math.Max(minimum, Math.Min(point.X, maximumX)),
            Math.Max(minimum, Math.Min(point.Y, maximumY)));
    }
}
