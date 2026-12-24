using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Infrastructure.Windowing.Previews;

internal static class ScreenCapture
{
    private const int HeaderLength = 40;
    private const uint CopySource = 0x00CC0020;

    // Waits until what was just placed on the screen is really there.
    public static void WaitForScreen()
    {
        Dwmapi.DwmFlush();
        Dwmapi.DwmFlush();
    }

    public static WindowPicture? TryRead(ScreenRect area)
    {
        var width = (int)area.Width;
        var height = (int)area.Height;
        if (width <= 0 || height <= 0) return null;

        var screen = User32.GetDC(0);
        var context = Gdi32.CreateCompatibleDC(screen);
        var header = new BitmapHeader { Length = HeaderLength, Width = width, Height = -height, Planes = 1, BitCount = 32 };
        var bitmap = Gdi32.CreateDIBSection(context, ref header, 0, out var bits, 0, 0);
        try
        {
            if (bitmap == 0) return null;
            var previous = Gdi32.SelectObject(context, bitmap);
            var isCopied = Gdi32.BitBlt(context, 0, 0, width, height, screen, (int)area.Left, (int)area.Top, CopySource);
            Gdi32.GdiFlush();
            Gdi32.SelectObject(context, previous);
            if (!isCopied) return null;
            var pixels = new int[width * height];
            Marshal.Copy(bits, pixels, 0, pixels.Length);
            return WindowPicture.FromScreen(MemoryMarshal.Cast<int, uint>(pixels), width, height);
        }
        finally
        {
            if (bitmap != 0) Gdi32.DeleteObject(bitmap);
            Gdi32.DeleteDC(context);
            User32.ReleaseDC(0, screen);
        }
    }
}
