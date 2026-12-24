using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Display;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Magnification
{
    [DllImport("Magnification.dll", SetLastError = true)] public static extern bool MagInitialize();
    [DllImport("Magnification.dll")] public static extern bool MagUninitialize();
    [DllImport("Magnification.dll", SetLastError = true)] public static extern bool MagSetFullscreenColorEffect(ref ColorEffect effect);
}
