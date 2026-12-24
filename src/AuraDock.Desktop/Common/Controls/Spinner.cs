using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace AuraDock.Desktop.Common.Controls;

internal sealed class Spinner : Grid
{
    private const double Thickness = 2.2;
    private static readonly Duration Turn = TimeSpan.FromSeconds(0.9);
    private readonly RotateTransform rotation = new();

    public Spinner(double size = 18)
    {
        Width = size;
        Height = size;
        VerticalAlignment = VerticalAlignment.Center;

        var track = new Ellipse { StrokeThickness = Thickness };
        track.SetResourceReference(Shape.StrokeProperty, "Divider");
        var arc = new Path
        {
            Data = CreateArc(size),
            Width = size,
            Height = size,
            StrokeThickness = Thickness,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            RenderTransform = rotation
        };
        rotation.CenterX = rotation.CenterY = size / 2;
        arc.SetResourceReference(Shape.StrokeProperty, "Accent");
        Children.Add(track);
        Children.Add(arc);

        // An animation that nobody sees would still keep the screen busy.
        IsVisibleChanged += (_, _) => rotation.BeginAnimation(RotateTransform.AngleProperty, IsVisible ? new DoubleAnimation(0, 360, Turn) { RepeatBehavior = RepeatBehavior.Forever } : null);
        Unloaded += (_, _) => rotation.BeginAnimation(RotateTransform.AngleProperty, null);
    }

    public static StackPanel CreateLine(string text)
    {
        var line = new StackPanel { Orientation = Orientation.Horizontal };
        line.Children.Add(new Spinner());
        line.Children.Add(new TextBlock { Text = text, Opacity = 0.75, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        return line;
    }

    // A quarter of the circle, from the top to the right.
    private static StreamGeometry CreateArc(double size)
    {
        var radius = (size - Thickness) / 2;
        var center = size / 2;
        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            context.BeginFigure(new Point(center, center - radius), false, false);
            context.ArcTo(new Point(center + radius, center), new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, false);
        }
        geometry.Freeze();
        return geometry;
    }
}
