using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing.Headers;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.Infrastructure.Windowing.Catalog;

namespace AuraDock.Infrastructure.Windowing.Headers;

internal static class HeaderInspector
{
    private const int StyleIndex = -16;
    private const int CaptionStyle = 0x00C00000;
    private const int SystemMenuStyle = 0x00080000;
    private const int ResizableStyle = 0x00040000;
    private const int MinimizeStyle = 0x00020000;
    private const int MaximizeStyle = 0x00010000;
    private const uint UnavailableState = 0x1;
    private const uint NearestMonitor = 2;
    private const int WindowBorder = 1;
    private const double DefaultDpi = 96;
    private const int Tolerance = 2;
    private const int MinimumHeight = 16;
    private const int MaximumHeight = 120;

    // Apps that draw their own header extend their content to the top of the window.
    // Covering all of it would hide tabs and menus, so only their buttons are replaced.
    public static WindowHeader? TryDescribe(nint window, Func<uint, HeaderOwner> getOwner, CaptionButtonLocator buttons)
    {
        var style = User32.GetWindowLongW(window, StyleIndex);
        var hasCaption = (style & CaptionStyle) == CaptionStyle;
        if ((!hasCaption && !WindowInspector.IsAppWindow(window)) || !WindowInspector.IsOnScreen(window)) return null;

        User32.GetWindowThreadProcessId(window, out var processId);
        var owner = getOwner(processId);
        if (!owner.CanBeControlled) return null;

        var isMaximized = User32.IsZoomed(window);
        var visible = GetVisibleBounds(window, isMaximized);
        var title = new TitleBarInfo { Size = Marshal.SizeOf<TitleBarInfo>() };
        var hasTitle = User32.GetTitleBarInfo(window, ref title);
        var isStandard = hasTitle && hasCaption && (style & SystemMenuStyle) != 0 && HasStandardTitleBar(window, title, visible);

        ButtonLayout? layout = null;
        ScreenRect? bounds;
        if (isStandard)
        {
            bounds = visible with { Height = title.Bounds.Bottom - visible.Top };
        }
        else
        {
            var scale = User32.GetDpiForWindow(window) / DefaultDpi;
            bounds = hasCaption ? GetButtonBounds(buttons.Locate(window, visible, isMaximized), visible, isMaximized ? 0 : WindowBorder) : null;
            if (bounds is null) layout = KnownButtonLayouts.Find(owner.ProcessName, visible.Width / scale);
            bounds ??= layout?.GetBounds(visible, scale);
        }
        if (bounds is not { } area) return null;

        return new WindowHeader(window, processId, owner.ProcessName, WindowInspector.GetTitle(window), area)
        {
            Coverage = isStandard ? HeaderCoverage.Full : layout is null ? HeaderCoverage.Buttons : HeaderCoverage.Dots,
            ButtonSpacing = layout?.Spacing ?? 0,
            IsActive = User32.GetForegroundWindow() == window,
            IsEnabled = User32.IsWindowEnabled(window),
            IsMaximized = isMaximized,
            HasRoundedCorners = !isMaximized && !User32.IsWindowArranged(window),
            CanResize = !isMaximized && (style & ResizableStyle) != 0,
            CanClose = !isStandard || (title.CloseState & UnavailableState) == 0,
            // Apps that draw their own buttons do not always declare them in the window style.
            CanMinimize = layout is not null || (style & MinimizeStyle) != 0,
            CanMaximize = layout is not null || (style & MaximizeStyle) != 0
        };
    }

    private static bool HasStandardTitleBar(nint window, TitleBarInfo title, ScreenRect visible)
    {
        var content = new NativePoint();
        return User32.ClientToScreen(window, ref content)
            && title.Bounds.Bottom - visible.Top is >= MinimumHeight and <= MaximumHeight
            && content.Y >= title.Bounds.Bottom - Tolerance;
    }

    private static ScreenRect? GetButtonBounds(CaptionButtons? buttons, ScreenRect visible, int border) =>
        buttons is null ? null : new ScreenRect(visible.Right - buttons.Width, visible.Top + border, buttons.Width - border, buttons.Height - border);

    // A maximized window hangs a few pixels over every edge of the monitor.
    private static ScreenRect GetVisibleBounds(nint window, bool isMaximized)
    {
        var bounds = WindowInspector.GetBounds(window);
        var monitor = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (!isMaximized || !User32.GetMonitorInfoW(User32.MonitorFromWindow(window, NearestMonitor), ref monitor)) return bounds;

        var left = Math.Max(bounds.Left, monitor.WorkArea.Left);
        var top = Math.Max(bounds.Top, monitor.WorkArea.Top);
        return new ScreenRect(left, top, Math.Min(bounds.Right, monitor.WorkArea.Right) - left, Math.Min(bounds.Bottom, monitor.WorkArea.Bottom) - top);
    }
}
