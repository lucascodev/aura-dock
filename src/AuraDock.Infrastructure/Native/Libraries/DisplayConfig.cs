using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Display;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class DisplayConfig
{
    public const uint ActivePaths = 0x2;
    // Not documented: the settings of Windows use these two numbers for the scale.
    public const uint ScaleInfoType = unchecked((uint)-3);
    public const uint ScaleStateType = unchecked((uint)-4);
    public const uint SourceNameType = 1;
    public const uint TargetNameType = 2;
    public const uint ColorInfoType = 9;
    public const uint ColorStateType = 10;

    [DllImport("user32.dll")] public static extern int GetDisplayConfigBufferSizes(uint flags, out uint pathCount, out uint modeCount);
    [DllImport("user32.dll")] public static extern int QueryDisplayConfig(uint flags, ref uint pathCount, [Out] DisplayPath[] paths, ref uint modeCount, [Out] DisplayMode64[] modes, nint topology);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int DisplayConfigGetDeviceInfo(ref DisplaySourceName request);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int DisplayConfigGetDeviceInfo(ref DisplayTargetName request);
    [DllImport("user32.dll")] public static extern int DisplayConfigGetDeviceInfo(ref DisplayColorInfo request);
    [DllImport("user32.dll")] public static extern int DisplayConfigGetDeviceInfo(ref DisplayScaleInfo request);
    [DllImport("user32.dll")] public static extern int DisplayConfigSetDeviceInfo(ref DisplayScaleState request);
    [DllImport("user32.dll")] public static extern int DisplayConfigSetDeviceInfo(ref DisplayColorState request);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool EnumDisplayDevicesW(string? device, uint index, ref DisplayDevice info, uint flags);
}
