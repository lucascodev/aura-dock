using System.Windows;
using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Files.Browser;

// A place at the edge of the window that opens with the size it had the last time.
internal sealed class PanelSlot
{
    private readonly Border area;
    private readonly DependencyObject track;
    private readonly DependencyProperty length;
    private readonly DependencyProperty minimumLength;
    private readonly double minimum;
    private double size;

    private PanelSlot(Border area, DependencyObject track, DependencyProperty length, DependencyProperty minimumLength, double minimum, double size)
    {
        this.area = area;
        this.track = track;
        this.length = length;
        this.minimumLength = minimumLength;
        this.minimum = minimum;
        this.size = Math.Max(size, minimum);
        Close();
    }

    public bool IsOpen { get; private set; }
    public double Size => IsOpen ? ((GridLength)track.GetValue(length)).Value : size;

    public static PanelSlot Create(Border area, ColumnDefinition column, double minimum, double size) => new(area, column, ColumnDefinition.WidthProperty, ColumnDefinition.MinWidthProperty, minimum, size);

    public static PanelSlot Create(Border area, RowDefinition row, double minimum, double size) => new(area, row, RowDefinition.HeightProperty, RowDefinition.MinHeightProperty, minimum, size);

    public void SetContent(UIElement? content) => area.Child = content;

    public void Open()
    {
        IsOpen = true;
        area.Visibility = Visibility.Visible;
        track.SetValue(minimumLength, minimum);
        track.SetValue(length, new GridLength(size));
    }

    public void Close()
    {
        size = Size;
        IsOpen = false;
        area.Visibility = Visibility.Collapsed;
        track.SetValue(minimumLength, 0d);
        track.SetValue(length, new GridLength(0));
    }
}
