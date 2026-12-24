using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming.Panels;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal sealed class LevelSlider : Border
{
    private readonly TextBlock glyph;
    private readonly Slider slider = new() { Minimum = 0, Maximum = 1, SmallChange = 0.02, LargeChange = 0.1, IsMoveToPointEnabled = true, VerticalAlignment = VerticalAlignment.Center };
    private readonly DispatcherTimer throttle = new() { Interval = TimeSpan.FromMilliseconds(80) };

    public LevelSlider(string label, string icon, double level, PopupBrushes brushes, double cornerRadius, TileStyle style, Action<double> change, Action? pressIcon = null)
    {
        var isPlain = style == TileStyle.Pills;
        var isModule = style == TileStyle.Modules;
        glyph = GlyphText.Create(icon, 16);
        slider.Value = level;
        // Monitors take a while to answer, so only the latest value of each interval is sent.
        slider.ValueChanged += (_, _) => throttle.Start();
        throttle.Tick += (_, _) =>
        {
            throttle.Stop();
            change(slider.Value);
        };

        var iconHost = new Border { Child = glyph, Width = 34, Background = System.Windows.Media.Brushes.Transparent, ToolTip = label };
        if (pressIcon is not null)
        {
            iconHost.Cursor = Cursors.Hand;
            iconHost.MouseLeftButtonUp += (_, _) => pressIcon();
        }
        var row = new DockPanel { Margin = new Thickness(4, 0, 12, 8) };
        row.Children.Add(iconHost);
        row.Children.Add(slider);

        var content = new StackPanel();
        if (!isPlain) content.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.SemiBold, FontSize = 13, Margin = new Thickness(isModule ? 18 : 12, isModule ? 10 : 8, 0, 0) });
        content.Children.Add(row);
        Child = content;
        if (isPlain) row.Margin = new Thickness(0, 6, 8, 6);
        if (isModule) row.Margin = new Thickness(10, 0, 18, 10);
        Background = isPlain || isModule ? null : brushes.Fill;
        CornerRadius = new CornerRadius(cornerRadius);
        Margin = new Thickness(isModule ? 0 : 4);
    }

    public void ShowIcon(string icon) => glyph.Text = icon;
}
