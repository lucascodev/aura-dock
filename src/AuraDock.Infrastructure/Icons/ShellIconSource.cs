using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.UseCases.Icons.Analysis;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Icons;

namespace AuraDock.Infrastructure.Icons;

public sealed class ShellIconSource : IIconSource
{
    private const int IconOnly = 4;
    private const int ScaleUp = 0x100;
    private const int AnyImage = 0;
    private const int HeaderLength = 40;

    private static readonly HashSet<string> MediaExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp", ".mp4", ".mov", ".mkv", ".webm" };

    public IconPixels? GetIcon(string target, int size)
    {
        var bitmap = GetBitmap(target, size);
        if (bitmap == 0) return null;
        try
        {
            return ReadPixels(bitmap, size);
        }
        finally
        {
            Gdi32.DeleteObject(bitmap);
        }
    }

    private static nint GetBitmap(string target, int size)
    {
        try
        {
            var id = typeof(IShellItemImageFactory).GUID;
            Shell32.SHCreateItemFromParsingName(target, 0, ref id, out IShellItemImageFactory factory);
            var requested = new NativeSize { Width = size, Height = size };
            var preferred = MediaExtensions.Contains(Path.GetExtension(target)) ? AnyImage : IconOnly | ScaleUp;
            if (factory.GetImage(requested, preferred, out var bitmap) == 0) return bitmap;
            return factory.GetImage(requested, AnyImage, out bitmap) == 0 ? bitmap : 0;
        }
        catch (Exception exception) when (exception is COMException or IOException or ArgumentException)
        {
            return 0;
        }
    }

    private static IconPixels? ReadPixels(nint bitmap, int size)
    {
        if (Gdi32.GetObjectW(bitmap, Marshal.SizeOf<BitmapInfo>(), out var info) == 0) return null;
        var width = Math.Min(size, info.Width);
        var height = Math.Min(size, Math.Abs(info.Height));
        var context = User32.GetDC(0);
        try
        {
            // A negative height asks GDI for top-down rows.
            var header = new BitmapHeader { Length = HeaderLength, Width = info.Width, Height = -Math.Abs(info.Height), Planes = 1, BitCount = 32 };
            var pixels = new byte[info.Width * Math.Abs(info.Height) * 4];
            var lines = Gdi32.GetDIBits(context, bitmap, 0, (uint)Math.Abs(info.Height), pixels, ref header, 0);
            if (lines == 0) return null;
            if (info.BitsPerPixel < 32 || !IconAlpha.IsUsed(pixels)) MakeOpaque(pixels);
            return IconFrameRemover.Apply(IconAlpha.Normalize(new IconPixels(size, CenterInSquare(pixels, info.Width, width, height, size))));
        }
        finally
        {
            User32.ReleaseDC(0, context);
        }
    }

    private static byte[] CenterInSquare(byte[] pixels, int sourceWidth, int width, int height, int size)
    {
        if (sourceWidth == size && height == size) return pixels;
        var result = new byte[size * size * 4];
        var left = (size - width) / 2;
        var top = (size - height) / 2;
        for (var row = 0; row < height; row++)
        {
            Array.Copy(pixels, row * sourceWidth * 4, result, (((top + row) * size) + left) * 4, width * 4);
        }
        return result;
    }

    private static void MakeOpaque(byte[] pixels)
    {
        for (var i = 3; i < pixels.Length; i += 4) pixels[i] = 255;
    }
}
