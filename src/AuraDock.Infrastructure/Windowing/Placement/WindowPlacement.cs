using System.Runtime.InteropServices;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

public sealed class WindowPlacement : IWindowPlacement
{
    private const int StyleIndex = -16;
    private const int ResizableStyle = 0x00040000;
    private const uint NearestMonitor = 2;
    private const uint NoOrderChange = 0x0004;
    private const uint NoActivate = 0x0010;
    private const uint Asynchronous = 0x4000;

    public bool CanResize(nint window) => (User32.GetWindowLongW(window, StyleIndex) & ResizableStyle) != 0;

    public bool IsMaximized(nint window) => User32.IsZoomed(window);

    public bool IsArranged(nint window) => User32.IsWindowArranged(window);

    public ScreenRect GetBounds(nint window) => WindowInspector.GetBounds(window);

    public ScreenRect GetFreeArea(int x, int y)
    {
        var monitor = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (!User32.GetMonitorInfoW(User32.MonitorFromPoint(new NativePoint { X = x, Y = y }, NearestMonitor), ref monitor)) return default;
        var area = monitor.WorkArea;
        return new ScreenRect(area.Left, area.Top, area.Right - area.Left, area.Bottom - area.Top);
    }

    public void Maximize(nint window) => User32.ShowWindowAsync(window, User32.MaximizeCommand);

    public void Place(nint window, ScreenRect bounds)
    {
        if (User32.IsZoomed(window)) User32.ShowWindow(window, User32.RestoreCommand);
        // The real window is a little larger than what is seen, because of invisible resize borders.
        var visible = WindowInspector.GetBounds(window);
        if (!User32.GetWindowRect(window, out var whole)) return;
        var left = bounds.Left - (visible.Left - whole.Left);
        var top = bounds.Top - (visible.Top - whole.Top);
        var width = bounds.Width + (whole.Right - whole.Left - visible.Width);
        var height = bounds.Height + (whole.Bottom - whole.Top - visible.Height);
        User32.SetWindowPos(window, 0, (int)left, (int)top, (int)width, (int)height, NoOrderChange | NoActivate | Asynchronous);
    }
}
