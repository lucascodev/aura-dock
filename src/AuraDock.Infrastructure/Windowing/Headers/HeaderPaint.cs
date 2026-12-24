using System.Globalization;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Windowing.Headers;

// The real title bar gets the same color, so nothing shows through while the overlay catches up with a drag.
internal static class HeaderPaint
{
    private const int CaptionColorAttribute = 35;
    private const int TextColorAttribute = 36;
    private const int DefaultColor = -1;

    public static void Apply(nint window, string color) => Set(window, ToColorReference(color));

    public static void Restore(nint window) => Set(window, DefaultColor);

    private static void Set(nint window, int color)
    {
        Dwmapi.DwmSetWindowAttribute(window, CaptionColorAttribute, ref color, sizeof(int));
        Dwmapi.DwmSetWindowAttribute(window, TextColorAttribute, ref color, sizeof(int));
    }

    private static int ToColorReference(string color)
    {
        var value = int.Parse(color.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return ((value & 0xFF) << 16) | (value & 0xFF00) | (value >> 16);
    }
}
