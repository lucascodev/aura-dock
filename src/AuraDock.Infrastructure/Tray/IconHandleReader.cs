using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Icons.Analysis;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.Infrastructure.Tray;

internal static class IconHandleReader
{
    private const int Size = 32;
    private const uint NormalDrawing = 0x3;
    private const int HeaderLength = 40;

    public static IconPixels? Read(uint icon)
    {
        var onBlack = Draw((nint)icon, 0);
        if (onBlack is null) return null;
        if (IconAlpha.IsUsed(onBlack)) return new IconPixels(Size, onBlack);

        // Old icons carry no transparency, so it is found by what changes between two backgrounds.
        var onWhite = Draw((nint)icon, 255);
        if (onWhite is null) return null;
        for (var i = 0; i < onBlack.Length; i += 4)
        {
            var isOpaque = onBlack[i] == onWhite[i] && onBlack[i + 1] == onWhite[i + 1] && onBlack[i + 2] == onWhite[i + 2];
            onBlack[i + 3] = isOpaque ? (byte)255 : (byte)0;
        }
        return new IconPixels(Size, onBlack);
    }

    private static byte[]? Draw(nint icon, byte background)
    {
        var screen = User32.GetDC(0);
        var context = Gdi32.CreateCompatibleDC(screen);
        User32.ReleaseDC(0, screen);
        var header = new BitmapHeader { Length = HeaderLength, Width = Size, Height = -Size, Planes = 1, BitCount = 32 };
        var bitmap = Gdi32.CreateDIBSection(context, ref header, 0, out var bits, 0, 0);
        if (bitmap == 0)
        {
            Gdi32.DeleteDC(context);
            return null;
        }
        var previous = Gdi32.SelectObject(context, bitmap);
        try
        {
            var pixels = new byte[Size * Size * 4];
            Array.Fill(pixels, background);
            Marshal.Copy(pixels, 0, bits, pixels.Length);
            if (!User32.DrawIconEx(context, 0, 0, icon, Size, Size, 0, 0, NormalDrawing)) return null;
            Gdi32.GdiFlush();
            Marshal.Copy(bits, pixels, 0, pixels.Length);
            return pixels;
        }
        finally
        {
            Gdi32.SelectObject(context, previous);
            Gdi32.DeleteObject(bitmap);
            Gdi32.DeleteDC(context);
        }
    }
}
