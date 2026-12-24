using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Infrastructure.Computer.Display;

public sealed class MonitorBrightness : IBrightnessControl
{
    private const uint PrimaryMonitor = 1;
    private (uint Minimum, uint Maximum) range = (0, 100);

    public double? GetLevel()
    {
        double? level = null;
        WithMonitor(monitor =>
        {
            if (!Dxva2.GetMonitorBrightness(monitor, out var minimum, out var current, out var maximum) || maximum <= minimum) return;
            range = (minimum, maximum);
            level = (current - minimum) / (double)(maximum - minimum);
        });
        return level;
    }

    public void SetLevel(double level) => WithMonitor(monitor =>
        Dxva2.SetMonitorBrightness(monitor, range.Minimum + (uint)Math.Round(Math.Clamp(level, 0, 1) * (range.Maximum - range.Minimum))));

    private static void WithMonitor(Action<nint> action)
    {
        var monitor = User32.MonitorFromPoint(new NativePoint(), PrimaryMonitor);
        if (!Dxva2.GetNumberOfPhysicalMonitorsFromHMONITOR(monitor, out var count) || count == 0) return;
        var monitors = new PhysicalMonitor[count];
        if (!Dxva2.GetPhysicalMonitorsFromHMONITOR(monitor, count, monitors)) return;
        try
        {
            action(monitors[0].Handle);
        }
        finally
        {
            foreach (var physical in monitors) Dxva2.DestroyPhysicalMonitor(physical.Handle);
        }
    }
}
