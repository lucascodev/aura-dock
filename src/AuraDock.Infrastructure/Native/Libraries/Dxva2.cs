using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Display;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Dxva2
{
    [DllImport("dxva2.dll")] public static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(nint monitor, out uint count);
    [DllImport("dxva2.dll", CharSet = CharSet.Unicode)] public static extern bool GetPhysicalMonitorsFromHMONITOR(nint monitor, uint count, [Out] PhysicalMonitor[] monitors);
    [DllImport("dxva2.dll")] public static extern bool DestroyPhysicalMonitor(nint monitor);
    [DllImport("dxva2.dll")] public static extern bool GetMonitorBrightness(nint monitor, out uint minimum, out uint current, out uint maximum);
    [DllImport("dxva2.dll")] public static extern bool SetMonitorBrightness(nint monitor, uint brightness);
}
