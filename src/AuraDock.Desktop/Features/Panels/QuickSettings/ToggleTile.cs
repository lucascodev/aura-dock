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
    private readonly bool fillsWhenOn;
    private readonly HoverButton button;
    private readonly Border circle;
    private readonly TextBlock glyph;
    private readonly TextBlock title;
    private readonly TextBlock status = new() { FontSize = 12, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis };

    public ToggleTile(string name, string icon, PopupBrushes brushes, double cornerRadius, bool fillsWhenOn, Action toggle, Action openSettings)
    {
        this.brushes = brushes;
        this.fillsWhenOn = fillsWhenOn;
        glyph = GlyphText.Create(icon, 15);
        circle = new Border { Width = CircleSize, Height = CircleSize, CornerRadius = new CornerRadius(CircleSize / 2), Child = glyph, Margin = new Thickness(0, 0, 10, 0) };

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        title = new TextBlock { Text = name, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        texts.Children.Add(title);
        texts.Children.Add(status);

        var layout = new DockPanel { Margin = new Thickness(9) };
        layout.Children.Add(circle);
        layout.Children.Add(texts);
        button = new HoverButton(layout, brushes.Fill, brushes.FillHover, cornerRadius, toggle);
        Child = button;
        Margin = new Thickness(4);
        ToolTip = "Botão direito abre as configurações";
        MouseRightButtonUp += (_, arguments) =>
        {
            arguments.Handled = true;
            openSettings();
        };
        Show(false, "");
    }

    public void Show(bool isOn, string text, string? icon = null)
    {
        circle.Background = fillsWhenOn ? null : isOn ? brushes.Accent : brushes.FillHover;
        glyph.Foreground = isOn ? Brushes.White : brushes.Text;
        if (fillsWhenOn)
        {
            button.SetBrushes(isOn ? brushes.Accent : brushes.Fill, isOn ? brushes.Accent : brushes.FillHover);
            title.Foreground = status.Foreground = glyph.Foreground;
        }
        if (icon is not null) glyph.Text = icon;
        status.Text = text;
        status.Visibility = text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}
