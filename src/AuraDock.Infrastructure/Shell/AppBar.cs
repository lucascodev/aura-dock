using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.Infrastructure.Tray;
using AuraDock.Infrastructure.Windowing.Surfaces;

namespace AuraDock.Infrastructure.Shell;

internal static class AppBar
{
    // Windows gives these messages to the first window named like the taskbar. When that is the one that receives the icons
    // of the tray, in this same program, Explorer answers that it changed the free area and leaves it as it was.
    public static nint Send(int message, ref AppBarData data)
    {
        var tray = NativeTrayWindow.FindOwn();
        if (tray != 0) OverlayWindow.SendToBack(tray);
        try
        {
            return Shell32.SHAppBarMessage(message, ref data);
        }
        finally
        {
            if (tray != 0) OverlayWindow.RaiseToTop(tray);
        }
    }
}
