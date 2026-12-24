using System.Windows;
using System.Windows.Media;

namespace AuraDock.Desktop.Common.Drawing;

// The same drawing of assets/brand/svg/icon.svg, in 128 by 128.
internal static class BrandMark
{
    private const string Screen = "M86 38V36A12 12 0 0 0 74 24H32A12 12 0 0 0 20 36V68A12 12 0 0 0 32 80H34.5";
    private const string Window = "M59 48H97A14 14 0 0 1 111 62V94A14 14 0 0 1 97 108H59A14 14 0 0 1 45 94V62A14 14 0 0 1 59 48Z";
    private const string TitleBar = "M59 48H97A14 14 0 0 1 111 62V66H45V62A14 14 0 0 1 59 48Z";

    private static readonly Brush Night = Freeze("#0B1B3F");
    private static readonly Brush Primary = Freeze("#2563EB");
    private static readonly Brush Light = Freeze("#3B82F6");
    private static readonly Brush Soft = Freeze("#60A5FA");
    private static readonly Brush Ice = Freeze("#DBEAFE");

    public static ImageSource Image { get; } = Create();

    private static DrawingImage Create()
    {
        var drawing = new DrawingGroup();
        using (var context = drawing.Open())
        {
            context.DrawRoundedRectangle(Night, null, new Rect(0, 0, 128, 128), 28, 28);
            context.DrawGeometry(null, new Pen(Primary, 7) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, Geometry.Parse(Screen));
            context.DrawGeometry(Light, null, Geometry.Parse(Window));
            context.DrawGeometry(Soft, null, Geometry.Parse(TitleBar));
            for (var i = 0; i < 3; i++) context.DrawEllipse(Night, null, new Point(57 + (i * 10), 57), 3.1, 3.1);
            context.DrawRoundedRectangle(Ice, null, new Rect(55, 85, 46, 11), 5.5, 5.5);
        }
        drawing.Freeze();
        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }

    private static SolidColorBrush Freeze(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }
}
