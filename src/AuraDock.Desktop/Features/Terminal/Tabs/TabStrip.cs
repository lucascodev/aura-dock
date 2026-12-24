using System.Windows;
using System.Windows.Controls;

namespace AuraDock.Desktop.Features.Terminal.Tabs;

// Every tab has the same width, and all of them shrink together when there is no room left.
internal sealed class TabStrip : Panel
{
    private const double PreferredWidth = 220;
    private const double SmallestWidth = 64;

    private readonly UIElement tools;
    private IReadOnlyList<TerminalTab> tabs = [];
    private double tabWidth = PreferredWidth;

    public TabStrip(UIElement tools)
    {
        this.tools = tools;
        Children.Add(tools);
    }

    // The order is kept apart from the children, so a tab can move while the mouse is still holding it.
    public void Show(IReadOnlyList<TerminalTab> ordered)
    {
        foreach (var gone in tabs.Except(ordered)) Children.Remove(gone);
        foreach (var added in ordered.Except(tabs)) Children.Add(added);
        tabs = [.. ordered];
        InvalidateMeasure();
        InvalidateArrange();
    }

    public int GetIndexAt(double x) => Math.Clamp((int)(x / tabWidth), 0, Math.Max(0, tabs.Count - 1));

    protected override Size MeasureOverride(Size availableSize)
    {
        tools.Measure(availableSize);
        var room = double.IsInfinity(availableSize.Width) ? double.PositiveInfinity : Math.Max(0, availableSize.Width - tools.DesiredSize.Width);
        tabWidth = tabs.Count == 0 ? PreferredWidth : Math.Clamp(room / tabs.Count, SmallestWidth, PreferredWidth);
        foreach (var tab in tabs) tab.Measure(new Size(tabWidth, availableSize.Height));
        return new Size(Math.Min(availableSize.Width, (tabWidth * tabs.Count) + tools.DesiredSize.Width), double.IsInfinity(availableSize.Height) ? 0 : availableSize.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var left = 0.0;
        foreach (var tab in tabs)
        {
            tab.Arrange(new Rect(left, 0, tabWidth, finalSize.Height));
            left += tabWidth;
        }
        tools.Arrange(new Rect(left, 0, tools.DesiredSize.Width, finalSize.Height));
        return finalSize;
    }
}
