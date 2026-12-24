using System.Windows;
using System.Windows.Media;

namespace AuraDock.Desktop.Features.Terminal.Tabs;

// The outline of the open tab: round on top, and with feet that curve into the terminal below.
internal sealed class TabShape : FrameworkElement
{
    public const double Foot = 8;
    private const double Corner = 9;

    public static readonly DependencyProperty FillProperty = DependencyProperty.Register(nameof(Fill), typeof(Brush), typeof(TabShape), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush? Fill
    {
        get => (Brush?)GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        var (width, height) = (ActualWidth, ActualHeight);
        if (Fill is null || width < 2 * Corner || height < Corner + Foot) return;
        var geometry = new StreamGeometry();
        using (var outline = geometry.Open())
        {
            outline.BeginFigure(new Point(-Foot, height), true, true);
            Curve(outline, 0, height - Foot, Foot, SweepDirection.Counterclockwise);
            outline.LineTo(new Point(0, Corner), false, false);
            Curve(outline, Corner, 0, Corner, SweepDirection.Clockwise);
            outline.LineTo(new Point(width - Corner, 0), false, false);
            Curve(outline, width, Corner, Corner, SweepDirection.Clockwise);
            outline.LineTo(new Point(width, height - Foot), false, false);
            Curve(outline, width + Foot, height, Foot, SweepDirection.Counterclockwise);
        }
        geometry.Freeze();
        drawingContext.DrawGeometry(Fill, null, geometry);
    }

    private static void Curve(StreamGeometryContext outline, double x, double y, double radius, SweepDirection direction) =>
        outline.ArcTo(new Point(x, y), new Size(radius, radius), 0, false, direction, false, false);
}
