using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace AuraDock.Desktop.Common.Windowing;

internal static class WindowGlass
{
    public static void Apply(Window window, bool isDark)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (HwndSource.FromHwnd(handle)?.CompositionTarget is { } target) target.BackgroundColor = Colors.Transparent;
        WindowPlatform.Surfaces.ApplyGlass(handle, isDark);
    }
}
