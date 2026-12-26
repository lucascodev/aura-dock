using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Windowing.Surfaces;

namespace AuraDock.Infrastructure.Windowing.Catalog;

internal static class WindowInspector
{
    private static readonly HashSet<string> ShellClasses =
        ["Progman", "WorkerW", "Shell_TrayWnd", "Windows.UI.Core.CoreWindow", "XamlExplorerHostIslandWindow"];

    public static bool IsAppWindow(nint window)
    {
        if (!User32.IsWindowVisible(window) || User32.GetWindowTextLengthW(window) == 0) return false;
        if (User32.GetWindow(window, User32.OwnerRelation) != 0) return false;
        if ((User32.GetWindowLongW(window, User32.ExtendedStyleIndex) & User32.ToolWindowStyle) != 0) return false;
        return !IsCloaked(window) && !IsShellWindow(window);
    }

    // Includes dialogs, which belong to another window and are not listed as apps.
    public static bool IsOnScreen(nint window) =>
        User32.IsWindowVisible(window) && !User32.IsIconic(window)
        && (User32.GetWindowLongW(window, User32.ExtendedStyleIndex) & User32.ToolWindowStyle) == 0
        && !IsOwnWindow(window) && !IsCloaked(window) && !IsShellWindow(window) && !IsFullscreen(window);

    public static bool IsOwnWindow(nint window)
    {
        User32.GetWindowThreadProcessId(window, out var processId);
        return processId == Environment.ProcessId;
    }

    public static AppWindow Describe(nint window)
    {
        var (name, path) = GetApp(window);
        return new AppWindow(window, name, path, IsFullscreen(window), User32.IsIconic(window), User32.IsZoomed(window), GetBounds(window)) { Title = GetTitle(window), IsPinned = OverlayWindow.IsTopmost(window), IsOverlay = IsClickThrough(window), WebApp = WebAppWindow.Find(window) };
    }

    // The plain window rectangle includes invisible resize borders.
    public static ScreenRect GetBounds(nint window)
    {
        var isKnown = Dwmapi.DwmGetWindowAttribute(window, Dwmapi.VisibleBoundsAttribute, out NativeRect bounds, Marshal.SizeOf<NativeRect>()) == 0
            || User32.GetWindowRect(window, out bounds);
        return isKnown ? new ScreenRect(bounds.Left, bounds.Top, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top) : default;
    }

    private static bool IsFullscreen(nint window)
    {
        // Overlays of recorders and video cards cover the whole screen without being an app in full screen.
        if (IsClickThrough(window) || User32.IsIconic(window) || !IsAppWindow(window) || !User32.GetWindowRect(window, out var bounds)) return false;
        return bounds.Left <= 0 && bounds.Top <= 0
            && bounds.Right >= User32.GetSystemMetrics(User32.ScreenWidthMetric)
            && bounds.Bottom >= User32.GetSystemMetrics(User32.ScreenHeightMetric);
    }

    public static string GetTitle(nint window)
    {
        var text = new StringBuilder(512);
        User32.GetWindowTextW(window, text, text.Capacity);
        return text.ToString();
    }

    private static bool IsClickThrough(nint window) =>
        (User32.GetWindowLongW(window, User32.ExtendedStyleIndex) & User32.ClickThroughStyle) != 0;

    private static bool IsCloaked(nint window) =>
        Dwmapi.DwmGetWindowAttribute(window, Dwmapi.CloakedAttribute, out int cloaked, sizeof(int)) == 0 && cloaked != 0;

    public static string GetClassName(nint window)
    {
        var name = new StringBuilder(256);
        User32.GetClassNameW(window, name, name.Capacity);
        return name.ToString();
    }

    private static bool IsShellWindow(nint window) => ShellClasses.Contains(GetClassName(window));

    private static (string Name, string Path) GetApp(nint window)
    {
        User32.GetWindowThreadProcessId(window, out var processId);
        var path = ProcessPath.Get(processId);
        var name = Path.GetFileNameWithoutExtension(path);
        return name.Equals(StoreAppWindow.HostName, StringComparison.OrdinalIgnoreCase) ? StoreAppWindow.Find(window) ?? (name, path) : (name, path);
    }
}
