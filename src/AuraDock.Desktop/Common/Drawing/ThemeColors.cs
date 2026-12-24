using System.Windows.Media;

namespace AuraDock.Desktop.Common.Drawing;

internal static class ThemeColors
{
    public static SolidColorBrush ToBrush(string hex, double opacity = 1)
    {
        var color = (Color)ColorConverter.ConvertFromString(hex);
        color.A = (byte)Math.Round(255 * opacity);
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
