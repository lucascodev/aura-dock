using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AuraDock.Desktop.Features.Tasks;

internal sealed class LoadGraph : Border
{
    private const int Capacity = 60;
    private const double GraphHeight = 50;
    private const double AutomaticMinimum = 64 * 1024;

    private readonly double? maximum;
    private readonly Queue<double> values = new();
    private readonly TextBlock text = new() { FontWeight = FontWeights.Bold, FontSize = 17, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock detail = new() { FontSize = 12, Opacity = 0.65, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly Polyline line = new() { StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round };
    private readonly Polygon area = new() { Opacity = 0.22 };
    private readonly Grid graph = new() { Height = GraphHeight, ClipToBounds = true, Margin = new Thickness(0, 6, 0, 0) };

    public LoadGraph(string title, double? maximum)
    {
        this.maximum = maximum;
        line.SetResourceReference(Shape.StrokeProperty, "Accent");
        area.SetResourceReference(Shape.FillProperty, "Accent");
        graph.Children.Add(area);
        graph.Children.Add(line);
        graph.SizeChanged += (_, _) => Draw();

        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold });
        content.Children.Add(text);
        content.Children.Add(detail);
        content.Children.Add(graph);
        Child = content;
        Margin = new Thickness(5, 0, 5, 0);
        Padding = new Thickness(13, 10, 13, 11);
        CornerRadius = new CornerRadius(12);
        SetResourceReference(BackgroundProperty, "Fill");
    }

    public void Add(double value, string headline, string description)
    {
        values.Enqueue(value);
        if (values.Count > Capacity) values.Dequeue();
        text.Text = headline;
        detail.Text = description;
        detail.ToolTip = description;
        Draw();
    }

    private void Draw()
    {
        var width = graph.ActualWidth;
        if (width <= 0 || values.Count < 2) return;
        var top = maximum ?? Math.Max(AutomaticMinimum, values.Max());
        var first = Capacity - values.Count;
        var points = new PointCollection(values.Select((value, index) =>
            new Point(width * (first + index) / (Capacity - 1), GraphHeight - 2 - (Math.Min(1, value / top) * (GraphHeight - 4)))));
        line.Points = points;
        area.Points = new PointCollection(points.Append(new Point(width, GraphHeight)).Append(new Point(points[0].X, GraphHeight)));
    }
}
