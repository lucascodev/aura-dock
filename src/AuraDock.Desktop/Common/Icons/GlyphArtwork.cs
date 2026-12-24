using System.Globalization;
using System.Windows;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;

namespace AuraDock.Desktop.Common.Icons;

internal static class GlyphArtwork
{
    private const double Size = 64;

    public static ImageSource Create(string glyph, string hexColor)
    {
        var typeface = new Typeface("Segoe Fluent Icons, Segoe MDL2 Assets");
        var text = new FormattedText(glyph, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, Size, ThemeColors.ToBrush(hexColor), 1);
        var drawing = new DrawingGroup();
        // The empty square keeps every glyph at the same size.
        drawing.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, Size, Size))));
        drawing.Children.Add(new GeometryDrawing(ThemeColors.ToBrush(hexColor), null, text.BuildGeometry(new Point(0, 0))));
        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }
}
