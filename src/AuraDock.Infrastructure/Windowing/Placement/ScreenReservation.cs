using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

internal sealed class ScreenReservation(nint window) : IScreenReservation
{
    private const int CallbackMessage = 0x0401;
    private const uint PrimaryMonitor = 1;
    private bool isActive;
    private (ScreenEdge Edge, int Thickness)? current;

    public bool Reserve(ScreenEdge edge, int thickness)
    {
        if (current == (edge, thickness)) return false;
        if (thickness <= 0)
        {
            Release();
            current = (edge, thickness);
            return true;
        }

        // Changing the place of the same reservation spares the windows from resizing twice, which some apps do not follow.
        current = (edge, thickness);
        Apply(edge, thickness);
        return true;
    }

    // Asks the system directly, because what WPF knows about the free area can be old.
    public bool IsHonored(out string freeArea)
    {
        var monitor = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        User32.GetMonitorInfoW(User32.MonitorFromPoint(new NativePoint(), PrimaryMonitor), ref monitor);
        var area = monitor.WorkArea;
        freeArea = $"{area.Left},{area.Top} a {area.Right},{area.Bottom}";
        if (current is not { Thickness: > 0 } place) return true;
        var distance = place.Edge switch
        {
            ScreenEdge.Left => area.Left,
            ScreenEdge.Top => area.Top,
            ScreenEdge.Right => User32.GetSystemMetrics(User32.ScreenWidthMetric) - area.Right,
            _ => User32.GetSystemMetrics(User32.ScreenHeightMetric) - area.Bottom
        };
        return Math.Abs(distance - place.Thickness) <= 1;
    }

    // Starts over, for when Windows did not follow the change of an existing strip.
    public void Renew()
    {
        if (current is not { } place) return;
        Release();
        Reserve(place.Edge, place.Thickness);
    }

    private void Apply(ScreenEdge edge, int thickness)
    {
        var data = CreateData();
        if (!isActive) Shell32.SHAppBarMessage(Shell32.NewAppBar, ref data);
        isActive = true;

        data.Edge = (int)edge;
        data.Bounds = new NativeRect
        {
            Right = User32.GetSystemMetrics(User32.ScreenWidthMetric),
            Bottom = User32.GetSystemMetrics(User32.ScreenHeightMetric)
        };
        Trim(ref data, edge, thickness);
        Shell32.SHAppBarMessage(Shell32.QueryAppBarPosition, ref data);
        Trim(ref data, edge, thickness);
        Shell32.SHAppBarMessage(Shell32.SetAppBarPosition, ref data);
    }

    private void Release()
    {
        current = null;
        if (!isActive) return;
        var data = CreateData();
        Shell32.SHAppBarMessage(Shell32.RemoveAppBar, ref data);
        isActive = false;
    }

    public void Dispose() => Release();

    private AppBarData CreateData() => new()
    {
        Length = Marshal.SizeOf<AppBarData>(),
        Window = window,
        CallbackMessage = CallbackMessage
    };

    private static void Trim(ref AppBarData data, ScreenEdge edge, int thickness)
    {
        switch (edge)
        {
            case ScreenEdge.Left: data.Bounds.Right = data.Bounds.Left + thickness; break;
            case ScreenEdge.Top: data.Bounds.Bottom = data.Bounds.Top + thickness; break;
            case ScreenEdge.Right: data.Bounds.Left = data.Bounds.Right - thickness; break;
            case ScreenEdge.Bottom: data.Bounds.Top = data.Bounds.Bottom - thickness; break;
        }
    }
}
