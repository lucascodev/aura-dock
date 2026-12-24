using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Animations;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Terminal.Plugins;

namespace AuraDock.Desktop.Features.Windowing.Snapping;

internal sealed class SnapBarWindow : Window
{
    private const double TileWidth = 104;
    private const double TileHeight = 60;
    private const double TileSpacing = 12;
    private const double ZoneSpacing = 3;
    private const double RestingOpacity = 0.22;

    private readonly List<(Border Element, ScreenRect Zone)> zones = [];
    private readonly PopupSurface surface;
    private readonly ShellTheme theme;
    private Border? highlighted;

    public SnapBarWindow(IReadOnlyList<SnapLayout> layouts, ShellTheme theme)
    {
        this.theme = theme;
        Title = "Barra de encaixe";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        SizeToContent = SizeToContent.WidthAndHeight;

        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(-TileSpacing / 2, 0, -TileSpacing / 2, 0) };
        foreach (var layout in layouts) row.Children.Add(CreateTile(layout));
        surface = new PopupSurface(row, theme, 14);
        Content = surface;
        surface.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Loaded += (_, _) => PopupAnimator.Play(surface, theme.Menu, false);
    }

    // Coordinates of the screen are in pixels, and the size of the bar follows the scale of the screen.
    public void ShowAt(double pointerX, ScreenRect area, double scale)
    {
        var width = surface.DesiredSize.Width * scale;
        var left = Math.Clamp(pointerX - (width / 2), area.Left, Math.Max(area.Left, area.Right - width));
        Left = left / scale;
        Top = area.Top / scale;
        var handle = new WindowInteropHelper(this).EnsureHandle();
        WindowPlatform.Surfaces.DisableActivation(handle);
        Show();
        WindowPlatform.Surfaces.MoveTo(handle, (int)left, (int)area.Top);
    }

    // The app being dragged holds the mouse, so the zone is found by position instead of mouse events.
    public ScreenRect? Highlight(int x, int y)
    {
        if (!IsLoaded) return null;
        var found = zones.FirstOrDefault(zone => Contains(zone.Element, new Point(x, y)));
        if (found.Element != highlighted)
        {
            if (highlighted is not null) Paint(highlighted, false);
            highlighted = found.Element;
            if (highlighted is not null) Paint(highlighted, true);
        }
        return highlighted is null ? null : found.Zone;
    }

    private Canvas CreateTile(SnapLayout layout)
    {
        var tile = new Canvas { Width = TileWidth, Height = TileHeight, Margin = new Thickness(TileSpacing / 2, 0, TileSpacing / 2, 0) };
        foreach (var zone in layout.Zones)
        {
            var element = new Border
            {
                Width = Math.Max(0, (zone.Width * (TileWidth + ZoneSpacing)) - ZoneSpacing),
                Height = Math.Max(0, (zone.Height * (TileHeight + ZoneSpacing)) - ZoneSpacing),
                CornerRadius = new CornerRadius(5)
            };
            Canvas.SetLeft(element, zone.Left * (TileWidth + ZoneSpacing));
            Canvas.SetTop(element, zone.Top * (TileHeight + ZoneSpacing));
            Paint(element, false);
            tile.Children.Add(element);
            zones.Add((element, zone));
        }
        return tile;
    }

    private void Paint(Border element, bool isHighlighted) =>
        element.Background = isHighlighted ? ThemeColors.ToBrush(theme.Appearance.AccentColor) : ThemeColors.ToBrush(theme.Menu.TextColor, RestingOpacity);

    private static bool Contains(Border element, Point pixel)
    {
        var point = element.PointFromScreen(pixel);
        return point.X >= 0 && point.Y >= 0 && point.X <= element.ActualWidth && point.Y <= element.ActualHeight;
    }
}
