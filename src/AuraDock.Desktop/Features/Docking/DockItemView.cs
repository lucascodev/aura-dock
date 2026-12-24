using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming;
using DockSide = System.Windows.Controls.Dock;

namespace AuraDock.Desktop.Features.Docking;

internal sealed class DockItemView : DockPanel
{
    private const double IndicatorThickness = 4;
    private const double LineLength = 16;
    private const double HighlightLine = 2;
    private const double ActiveFill = 0.18;
    private const double OpenFill = 0.06;
    private const double OpenLine = 0.35;

    private readonly FrameworkElement icon;
    private readonly Border indicator;
    private readonly DockTheme theme;
    private readonly string accentColor;

    public DockItemView(DockEntry entry, FrameworkElement icon, ShellTheme shell)
    {
        Entry = entry;
        theme = shell.Dock;
        accentColor = shell.Appearance.AccentColor;
        this.icon = icon;
        indicator = Highlights ? CreateHighlightLine(theme) : CreateIndicator(theme);

        Background = Brushes.Transparent;
        var isBottom = theme.Position == DockPosition.Bottom;
        var spacing = isBottom ? new Thickness(theme.IconSpacing, 0, theme.IconSpacing, 0) : new Thickness(0, theme.IconSpacing, 0, theme.IconSpacing);
        if (Highlights) FillPlace(spacing, isBottom);
        else Margin = spacing;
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
            _ => Highlights ? DockSide.Top : DockSide.Bottom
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

    public void SetState(bool isRunning, bool isActive)
    {
        indicator.Visibility = isRunning && theme.Indicator != IndicatorStyle.None ? Visibility.Visible : Visibility.Hidden;
        if (!Highlights) return;
        var ink = DockInk.GetColor(theme);
        Background = isActive ? ThemeColors.ToBrush(ink, ActiveFill) : isRunning ? ThemeColors.ToBrush(ink, OpenFill) : Brushes.Transparent;
        indicator.Background = isActive ? ThemeColors.ToBrush(accentColor) : ThemeColors.ToBrush(ink, OpenLine);
    }

    private bool Highlights => theme.Indicator == IndicatorStyle.Highlight;

    // The space around the icon belongs to it, and lights up together.
    private void FillPlace(Thickness spacing, bool isBottom)
    {
        icon.Margin = spacing;
        if (isBottom) MinHeight = theme.Thickness;
        else MinWidth = theme.Thickness;
    }

    private static Border CreateHighlightLine(DockTheme theme)
    {
        var isBottom = theme.Position == DockPosition.Bottom;
        return new Border { Height = isBottom ? HighlightLine : double.NaN, Width = isBottom ? double.NaN : HighlightLine, Visibility = Visibility.Hidden };
    }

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
            Background = ThemeColors.ToBrush(DockInk.GetColor(theme)),
            Visibility = Visibility.Hidden
        };
    }
}
