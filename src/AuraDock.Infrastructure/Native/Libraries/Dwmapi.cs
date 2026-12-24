using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Windowing;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Dwmapi
{
    public const int VisibleBoundsAttribute = 9;
    public const int CloakedAttribute = 14;
    public const int DarkModeAttribute = 20;
    public const int CornerPreferenceAttribute = 33;
    public const int BackdropAttribute = 38;

    [DllImport("dwmapi.dll")] public static extern int DwmFlush();
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(nint window, int attribute, out int value, int length);
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(nint window, int attribute, out NativeRect value, int length);
    [DllImport("dwmapi.dll")] public static extern int DwmRegisterThumbnail(nint destination, nint source, out nint thumbnail);
    [DllImport("dwmapi.dll")] public static extern int DwmUnregisterThumbnail(nint thumbnail);
    [DllImport("dwmapi.dll")] public static extern int DwmQueryThumbnailSourceSize(nint thumbnail, out NativeSize size);
    [DllImport("dwmapi.dll")] public static extern int DwmUpdateThumbnailProperties(nint thumbnail, ref ThumbnailProperties properties);
    [DllImport("dwmapi.dll")] public static extern int DwmEnableBlurBehindWindow(nint window, ref BlurBehind blur);
    [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int length);
}
