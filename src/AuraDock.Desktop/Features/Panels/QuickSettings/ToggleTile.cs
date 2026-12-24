using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal sealed class ToggleTile : Border
{
    private const double CircleSize = 34;

    private readonly PopupBrushes brushes;
    private readonly TileShape shape;
    private readonly double cornerRadius;
    private readonly HoverButton button;
    private readonly Border circle;
    private readonly TextBlock glyph;
    private readonly TextBlock title;
    private readonly TextBlock status = new() { FontSize = 12, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis };

    public ToggleTile(string name, string icon, PopupBrushes brushes, double cornerRadius, TileShape shape, Action toggle, Action openSettings)
    {
        this.brushes = brushes;
        this.shape = shape;
        this.cornerRadius = cornerRadius;
        glyph = GlyphText.Create(icon, 15);
        circle = new Border { Width = CircleSize, Height = CircleSize, CornerRadius = new CornerRadius(CircleSize / 2), Child = glyph, Margin = new Thickness(0, 0, 10, 0) };

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        title = new TextBlock { Text = name, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        texts.Children.Add(title);
        texts.Children.Add(status);

        button = new HoverButton(CreateLayout(texts), IsModule ? Brushes.Transparent : brushes.Fill, brushes.FillHover, cornerRadius, toggle);
        Child = button;
        Margin = new Thickness(IsModule ? 0 : 4);
        // Without the name on it, only the tip tells what a circle is.
        ToolTip = shape == TileShape.Circle ? $"{name}\n{T("Right-click opens the settings")}" : T("Right-click opens the settings");
        MouseRightButtonUp += (_, arguments) =>
        {
            arguments.Handled = true;
            openSettings();
        };
        Show(false, "");
    }

    private bool IsModule => shape is TileShape.Capsule or TileShape.Circle;

    public void Show(bool isOn, string text, string? icon = null)
    {
        glyph.Foreground = isOn ? IsModule ? brushes.Accent : Brushes.White : brushes.Text;
        circle.Background = shape switch
        {
            TileShape.Pill => null,
            TileShape.Circle => isOn ? Brushes.White : null,
            TileShape.Capsule => isOn ? Brushes.White : brushes.FillHover,
            _ => isOn ? brushes.Accent : brushes.FillHover
        };
        if (shape == TileShape.Pill)
        {
            button.SetBrushes(isOn ? brushes.Accent : brushes.Fill, isOn ? brushes.Accent : brushes.FillHover);
            title.Foreground = status.Foreground = glyph.Foreground;
        }
        if (icon is not null) glyph.Text = icon;
        status.Text = text;
        status.Visibility = text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private FrameworkElement CreateLayout(StackPanel texts)
    {
        if (shape == TileShape.Circle)
        {
            // Fills what the border of the module leaves.
            circle.Width = circle.Height = double.NaN;
            circle.CornerRadius = new CornerRadius(cornerRadius);
            circle.Margin = new Thickness(0);
            return circle;
        }
        var layout = new DockPanel { Margin = new Thickness(9), VerticalAlignment = VerticalAlignment.Center };
        layout.Children.Add(circle);
        layout.Children.Add(texts);
        return layout;
    }
}
