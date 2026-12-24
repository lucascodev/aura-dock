using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Drawing;

namespace AuraDock.Desktop.Common.Controls;

internal sealed class UsageBar : Grid
{
    public UsageBar(double fraction, double height, string? color = null)
    {
        var used = Math.Clamp(fraction, 0, 1);
        Height = height;
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(used, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1 - used, GridUnitType.Star) });
        var track = CreateBar("Fill", height);
        SetColumnSpan(track, 2);
        Children.Add(track);
        var bar = CreateBar("Accent", height);
        if (color is not null) bar.Background = ThemeColors.ToBrush(color);
        Children.Add(bar);
    }

    private static Border CreateBar(string resource, double height)
    {
        var bar = new Border { CornerRadius = new CornerRadius(height / 2) };
        bar.SetResourceReference(Border.BackgroundProperty, resource);
        return bar;
    }
}
