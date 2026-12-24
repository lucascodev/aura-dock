using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;

namespace AuraDock.Desktop.Features.Terminal.Assistance;

internal sealed class TypoBar : Border
{
    private readonly StackPanel content = new() { Orientation = Orientation.Horizontal };

    public TypoBar()
    {
        Visibility = Visibility.Collapsed;
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Bottom;
        Margin = new Thickness(0, 0, 20, 12);
        Padding = new Thickness(14, 8, 8, 8);
        CornerRadius = new CornerRadius(12);
        BorderThickness = new Thickness(1);
        SetResourceReference(BorderBrushProperty, "Divider");
        SetResourceReference(BackgroundProperty, "Panel");
        Child = content;
    }

    public string Correction { get; private set; } = "";

    public void Show(string correction, Action accept)
    {
        Correction = correction;
        content.Children.Clear();
        content.Children.Add(new TextBlock { Text = T("Did you mean"), Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
        var button = PillButton.Create(correction, accept, true);
        button.Margin = new Thickness(0);
        button.ToolTip = T("Ctrl + Space");
        button.Focusable = false;
        content.Children.Add(button);
        Visibility = Visibility.Visible;
    }

    public void Hide()
    {
        Correction = "";
        Visibility = Visibility.Collapsed;
    }
}
