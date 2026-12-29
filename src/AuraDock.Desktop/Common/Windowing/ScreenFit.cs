using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Common.Windowing;

internal static class ScreenFit
{
    private const double Nudge = 4;

    // While the scale changes, WPF keeps the new size of a window without giving it to Windows, so an open window is placed in pixels.
    // Never in both ways: they round half a pixel differently, and the window would change size forever.
    public static void FitTo(this Window window, Rect units)
    {
        if (window.IsVisible)
        {
            var scale = PrimaryScreen.Scale;
            var handle = new WindowInteropHelper(window).Handle;
            var pixels = new ScreenRect(units.Left * scale, units.Top * scale, units.Width * scale, units.Height * scale);
            // Windows only tells the new scale to a window at the back when the size of the window changes.
            if (VisualTreeHelper.GetDpi(window).DpiScaleX != scale) WindowPlatform.Surfaces.Place(handle, pixels with { Height = pixels.Height - Nudge });
            WindowPlatform.Surfaces.Place(handle, pixels);
            return;
        }
        // The bar of the panel is as wide as its content, which has no size before it is shown.
        if (window.SizeToContent == SizeToContent.Manual) window.Width = units.Width;
        window.Height = units.Height;
        window.Left = units.Left;
        window.Top = units.Top;
    }

    // The message about the scale arrives at each window at its own time, and the window is still being resized when it does.
    public static void WhenScaleChanges(this Window window, Action fit) =>
        window.DpiChanged += (_, _) => window.Dispatcher.BeginInvoke(fit);
}
