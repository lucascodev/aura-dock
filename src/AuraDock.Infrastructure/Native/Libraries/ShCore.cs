using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class ShCore
{
    [DllImport("shcore.dll")] public static extern int GetDpiForMonitor(nint monitor, int kind, out uint horizontal, out uint vertical);
}
