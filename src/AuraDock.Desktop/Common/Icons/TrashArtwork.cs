using System.Windows;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;

namespace AuraDock.Desktop.Common.Icons;

internal static class TrashArtwork
{
    private const string BodyShape = "M 24,30 L 76,30 L 70,86 Q 69.500,92 63,92 L 37,92 Q 30.500,92 30,86 Z";
    private const string RibShape = "M 38,40 L 41,82 M 50,40 L 50,82 M 62,40 L 59,82";

    private static readonly (string Shape, string Color)[] Papers =
    [
        ("M 32,32 L 40,14 L 54,20 L 50,34 Z", "#FFFFFF"),
        ("M 48,32 L 56,12 L 70,20 L 66,34 Z", "#DCE6EF"),
        ("M 42,34 L 46,22 L 60,24 L 58,34 Z", "#F4F7FA")
    ];

    public static ImageSource Create(bool isEmpty)
    {
        var drawing = new DrawingGroup();
        drawing.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, 100, 100))));
        if (!isEmpty)
        {
            foreach (var (shape, color) in Papers)
            {
                drawing.Children.Add(new GeometryDrawing(ThemeColors.ToBrush(color), new Pen(ThemeColors.ToBrush("#A9B6C2"), 1), Geometry.Parse(shape)));
            }
        }
        var body = new LinearGradientBrush(ThemeColors.ToBrush("#F4F7FA", 0.96).Color, ThemeColors.ToBrush("#B4C0CC", 0.96).Color, 90);
        drawing.Children.Add(new GeometryDrawing(body, new Pen(ThemeColors.ToBrush("#FFFFFF", 0.9), 1.5), Geometry.Parse(BodyShape)));
        var rib = new Pen(ThemeColors.ToBrush("#7F8D9B", 0.7), 3) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        drawing.Children.Add(new GeometryDrawing(null, rib, Geometry.Parse(RibShape)));
        drawing.Children.Add(new GeometryDrawing(ThemeColors.ToBrush("#FFFFFF"), null, new RectangleGeometry(new Rect(20, 26, 60, 7), 3.5, 3.5)));
        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }
}
