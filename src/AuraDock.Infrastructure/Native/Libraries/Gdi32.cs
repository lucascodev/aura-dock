using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class Gdi32
{
    [DllImport("gdi32.dll")] public static extern nint CreateCompatibleDC(nint context);
    [DllImport("gdi32.dll")] public static extern bool DeleteDC(nint context);
    [DllImport("gdi32.dll")] public static extern nint SelectObject(nint context, nint item);
    [DllImport("gdi32.dll")] public static extern bool BitBlt(nint target, int left, int top, int width, int height, nint source, int sourceLeft, int sourceTop, uint operation);
    [DllImport("gdi32.dll")] public static extern bool GdiFlush();
    [DllImport("gdi32.dll")] public static extern nint CreateDIBSection(nint context, ref BitmapHeader header, uint usage, out nint bits, nint section, uint offset);
    [DllImport("gdi32.dll")] public static extern uint GetPixel(nint context, int x, int y);
    [DllImport("gdi32.dll")] public static extern int GetDIBits(nint context, nint bitmap, uint start, uint lines, byte[] bits, ref BitmapHeader info, uint usage);
    [DllImport("gdi32.dll")] public static extern int GetObjectW(nint handle, int length, out BitmapInfo info);
    [DllImport("gdi32.dll")] public static extern nint CreateRectRgn(int left, int top, int right, int bottom);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(nint handle);
}
