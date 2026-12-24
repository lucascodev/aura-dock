using AuraDock.Domain.Windowing.Headers;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Windowing.Headers;

internal static class HeaderColorSampler
{
    private const uint RootAncestor = 2;
    private const uint InvalidColor = 0xFFFFFFFF;
    private const int DistanceFromButtons = 8;
    private const int DistanceFromTop = 4;

    // Reads the empty strip beside the buttons, only when no other window covers it.
    public static HeaderColorSample? TrySample(WindowHeader header)
    {
        var x = (int)header.Bounds.Left - DistanceFromButtons;
        var screen = User32.GetDC(0);
        try
        {
            var background = Read(screen, header.Handle, x, (int)header.Bounds.Top + DistanceFromTop);
            if (background is null) return null;
            return new HeaderColorSample(background, Read(screen, header.Handle, x, (int)header.Bounds.Bottom - 1) ?? background);
        }
        finally
        {
            User32.ReleaseDC(0, screen);
        }
    }

    private static string? Read(nint screen, nint window, int x, int y)
    {
        if (User32.GetAncestor(User32.WindowFromPoint(new NativePoint { X = x, Y = y }), RootAncestor) != window) return null;
        var color = Gdi32.GetPixel(screen, x, y);
        return color == InvalidColor ? null : $"#{color & 0xFF:X2}{(color >> 8) & 0xFF:X2}{(color >> 16) & 0xFF:X2}";
    }
}
