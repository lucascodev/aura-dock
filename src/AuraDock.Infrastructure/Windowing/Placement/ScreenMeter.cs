using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

public sealed class ScreenMeter : IScreenMeter
{
    private const uint PrimaryMonitor = 1;
    private const int EffectiveDpi = 0;
    private const double DefaultDpi = 96;

    public ScreenMeasures Measure()
    {
        var monitor = User32.MonitorFromPoint(new NativePoint(), PrimaryMonitor);
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        User32.GetMonitorInfoW(monitor, ref info);
        var scale = ShCore.GetDpiForMonitor(monitor, EffectiveDpi, out _, out var dpi) == 0 ? dpi / DefaultDpi : 1;
        return new ScreenMeasures(ToRect(info.Bounds), ToRect(info.WorkArea), scale);
    }

    private static ScreenRect ToRect(NativeRect bounds) => new(bounds.Left, bounds.Top, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
}
