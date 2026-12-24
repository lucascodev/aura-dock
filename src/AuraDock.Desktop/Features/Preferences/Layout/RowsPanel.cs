using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AuraDock.Desktop.Features.Preferences.Layout;

// Draws the lines between the rows by itself, because rows may hide after they are read.
internal sealed class RowsPanel : StackPanel
{
    public static readonly DependencyProperty LineProperty =
        DependencyProperty.Register(nameof(Line), typeof(Brush), typeof(RowsPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty LineInsetProperty =
        DependencyProperty.Register(nameof(LineInset), typeof(double), typeof(RowsPanel), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

    private static readonly Thickness RowPadding = new(16, 12, 16, 12);

    public RowsPanel()
    {
        SetResourceReference(LineProperty, "Divider");
        SetResourceReference(LineInsetProperty, "CardLineInset");
    }

    public Brush? Line
    {
        get => (Brush?)GetValue(LineProperty);
        set => SetValue(LineProperty, value);
    }

    public double LineInset
    {
        get => (double)GetValue(LineInsetProperty);
        set => SetValue(LineInsetProperty, value);
    }

    protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(visualAdded, visualRemoved);
        switch (visualAdded)
        {
            case Border row:
                row.Padding = RowPadding;
                row.BorderThickness = new Thickness(0);
                break;
            case FrameworkElement other:
                other.Margin = RowPadding;
                break;
        }
    }

    protected override void OnRender(DrawingContext context)
    {
        base.OnRender(context);
        if (Line is null) return;
        var visible = InternalChildren.OfType<FrameworkElement>().Where(child => child.Visibility == Visibility.Visible && child.ActualHeight > 0).Skip(1);
        foreach (var child in visible)
        {
            var top = VisualTreeHelper.GetOffset(child).Y - child.Margin.Top;
            context.DrawRectangle(Line, null, new Rect(LineInset, top, Math.Max(0, ActualWidth - LineInset), 1));
        }
    }
}
