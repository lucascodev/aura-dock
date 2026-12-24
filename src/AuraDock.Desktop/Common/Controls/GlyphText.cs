using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AuraDock.Desktop.Common.Controls;

internal static class GlyphText
{
    public static readonly FontFamily Family = new("Segoe Fluent Icons, Segoe MDL2 Assets");

    public static TextBlock Create(string glyph, double size) => new()
    {
        Text = glyph,
        FontFamily = Family,
        FontSize = size,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };
}
