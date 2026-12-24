using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.Desktop.Common.Icons;

internal static class FolderArtwork
{
    private const string BackShape = "M 8,26 Q 8,18 16,18 L 37,18 Q 41,18 44,22 L 49,28 L 84,28 Q 92,28 92,36 L 92,74 Q 92,82 84,82 L 16,82 Q 8,82 8,74 Z";
    private const string FrontShape = "M 8,44 Q 8,37 15,37 L 85,37 Q 92,37 92,44 L 92,74 Q 92,82 84,82 L 16,82 Q 8,82 8,74 Z";
    private const string ShineShape = "M 8,44 Q 8,37 15,37 L 85,37 Q 92,37 92,44 L 92,45.5 Q 92,38.500 85,38.500 L 15,38.500 Q 8,38.500 8,45.500 Z";

    public static ImageSource Create(string hexColor)
    {
        var color = RgbColor.FromHex(hexColor);
        var drawing = new DrawingGroup();
        // An invisible square keeps the folder centered in the same box as file icons.
        drawing.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new System.Windows.Rect(0, 0, 100, 100))));
        drawing.Children.Add(Draw(BackShape, color.MixWith(RgbColor.Black, 0.18), color.MixWith(RgbColor.Black, 0.3)));
        drawing.Children.Add(Draw(FrontShape, color.MixWith(RgbColor.White, 0.35), color));
        drawing.Children.Add(new GeometryDrawing(ThemeColors.ToBrush("#FFFFFF", 0.55), null, Geometry.Parse(ShineShape)));
        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }

    private static GeometryDrawing Draw(string shape, RgbColor top, RgbColor bottom) => new(
        new LinearGradientBrush(ThemeColors.ToBrush(top.ToHex()).Color, ThemeColors.ToBrush(bottom.ToHex()).Color, 90),
        null,
        Geometry.Parse(shape));
}
