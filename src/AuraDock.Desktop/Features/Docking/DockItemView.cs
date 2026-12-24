using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming.Docking;
using AuraDock.UseCases.Icons.Processing;
using DockSide = System.Windows.Controls.Dock;

namespace AuraDock.Desktop.Features.Docking;

internal sealed class DockItemView : DockPanel
{
    private const double IndicatorThickness = 4;
    private const double LineLength = 16;

    private readonly FrameworkElement icon;
    private readonly Border indicator;
    private readonly bool canShowIndicator;

    public DockItemView(DockEntry entry, FrameworkElement icon, DockTheme theme)
    {
        Entry = entry;
        this.icon = icon;
        canShowIndicator = theme.Indicator != IndicatorStyle.None;
        indicator = CreateIndicator(theme);

        Background = Brushes.Transparent;
        var isBottom = theme.Position == DockPosition.Bottom;
        Margin = isBottom ? new Thickness(theme.IconSpacing, 0, theme.IconSpacing, 0) : new Thickness(0, theme.IconSpacing, 0, theme.IconSpacing);
        VerticalAlignment = isBottom ? VerticalAlignment.Bottom : VerticalAlignment.Center;
        HorizontalAlignment = theme.Position switch
        {
            DockPosition.Left => HorizontalAlignment.Left,
            DockPosition.Right => HorizontalAlignment.Right,
            _ => HorizontalAlignment.Center
        };
        SetDock(indicator, theme.Position switch
        {
            DockPosition.Left => DockSide.Left,
            DockPosition.Right => DockSide.Right,
            _ => DockSide.Bottom
        });
        Children.Add(indicator);
        Children.Add(icon);
    }

    public DockEntry Entry { get; }

    public FrameworkElement Icon => icon;

    public void SetSize(double size)
    {
        icon.Width = size;
        icon.Height = size;
    }

    public void SetRunning(bool isRunning) =>
        indicator.Visibility = isRunning && canShowIndicator ? Visibility.Visible : Visibility.Hidden;

    private static Border CreateIndicator(DockTheme theme)
    {
        var length = theme.Indicator == IndicatorStyle.Line ? LineLength : IndicatorThickness;
        var isBottom = theme.Position == DockPosition.Bottom;
        return new Border
        {
            Width = isBottom ? length : IndicatorThickness,
            Height = isBottom ? IndicatorThickness : length,
            Margin = theme.Position switch
            {
                DockPosition.Left => new Thickness(0, 0, 3, 0),
                DockPosition.Right => new Thickness(3, 0, 0, 0),
                _ => new Thickness(0, 3, 0, 0)
            },
            CornerRadius = new CornerRadius(IndicatorThickness / 2),
            Background = RgbColor.FromHex(theme.TintColor).Luminance > 150 && theme.TintOpacity > 0.6 ? ThemeColors.ToBrush("#2E2E32") : Brushes.White,
            Visibility = Visibility.Hidden
        };
    }
}
