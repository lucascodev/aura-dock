using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Panels.Sound;

internal sealed class VolumeDisplay : Window
{
    private const double TrackLength = 170;
    private const double TrackThickness = 6;
    private const double Gap = 16;
    private const string SoundGlyph = "\uE767";
    private const string SilentGlyph = "\uE74F";
    private static readonly TimeSpan VisibleTime = TimeSpan.FromSeconds(1.5);

    private readonly TextBlock glyph = GlyphText.Create(SoundGlyph, 18);
    private readonly TextBlock number = new() { Width = 40, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
    private readonly Border level = new() { Height = TrackThickness, CornerRadius = new CornerRadius(TrackThickness / 2), HorizontalAlignment = HorizontalAlignment.Left };
    private readonly DispatcherTimer timer = new() { Interval = VisibleTime };

    public VolumeDisplay(ShellTheme theme)
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        IsHitTestVisible = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        Foreground = ThemeColors.ToBrush(theme.Menu.TextColor);

        var brushes = new PopupBrushes(theme);
        level.Background = brushes.Accent;
        var track = new Border
        {
            Child = level, Width = TrackLength, Height = TrackThickness, CornerRadius = level.CornerRadius,
            Background = brushes.Fill, Margin = new Thickness(12, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center
        };
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var part in new UIElement[] { glyph, track, number }) row.Children.Add(part);
        var surface = new PopupSurface(row, theme, 14);
        Content = surface;
        WindowPlatform.Surfaces.DisableActivation(new WindowInteropHelper(this).EnsureHandle());

        surface.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        var dock = theme.Dock.Position == DockPosition.Bottom ? theme.Dock.Thickness + (2 * theme.Dock.EdgeDistance) : 0;
        Left = (SystemParameters.PrimaryScreenWidth - surface.DesiredSize.Width) / 2;
        Top = SystemParameters.PrimaryScreenHeight - dock - surface.DesiredSize.Height - Gap;

        timer.Tick += (_, _) => Close();
        Closed += (_, _) => timer.Stop();
    }

    public void ShowLevel(double value)
    {
        glyph.Text = value > 0 ? SoundGlyph : SilentGlyph;
        level.Width = TrackLength * value;
        number.Text = $"{value * 100:0}%";
        timer.Stop();
        timer.Start();
        Show();
    }
}
