using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Popups;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class MeterRow : StackPanel
{
    private const double BarHeight = 6;

    private readonly TextBlock value = new() { FontWeight = FontWeights.SemiBold };
    private readonly ColumnDefinition used = new() { Width = new GridLength(0, GridUnitType.Star) };
    private readonly ColumnDefinition free = new() { Width = new GridLength(1, GridUnitType.Star) };

    public MeterRow(string label, PopupBrushes brushes)
    {
        Margin = new Thickness(0, 0, 0, 10);
        var header = new DockPanel();
        DockPanel.SetDock(value, System.Windows.Controls.Dock.Right);
        header.Children.Add(value);
        header.Children.Add(new TextBlock { Text = label, Opacity = 0.75 });

        var bar = new Grid { Height = BarHeight, Margin = new Thickness(0, 5, 0, 0) };
        bar.ColumnDefinitions.Add(used);
        bar.ColumnDefinitions.Add(free);
        var track = new Border { CornerRadius = new CornerRadius(BarHeight / 2), Background = brushes.Fill };
        Grid.SetColumnSpan(track, 2);
        bar.Children.Add(track);
        bar.Children.Add(new Border { CornerRadius = new CornerRadius(BarHeight / 2), Background = brushes.Accent });

        Children.Add(header);
        Children.Add(bar);
    }

    public void Show(double percent, string text)
    {
        var limited = Math.Clamp(percent, 0, 100);
        used.Width = new GridLength(limited, GridUnitType.Star);
        free.Width = new GridLength(100 - limited, GridUnitType.Star);
        value.Text = text;
    }
}
