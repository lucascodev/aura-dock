using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal static class StorageParts
{
    public static TextBlock CreateHeading(string text) => new() { Text = text, FontWeight = FontWeights.Bold, FontSize = 15, Margin = new Thickness(2, 14, 0, 8) };

    public static TextBlock CreateNote(string text) => new() { Text = text, Opacity = 0.7, TextWrapping = TextWrapping.Wrap };

    public static Button CreatePill(string text, Action execute, bool isMain = false)
    {
        var button = PillButton.Create(text, execute, isMain);
        button.Margin = new Thickness(0);
        return button;
    }

    public static StackPanel CreateSide(params FrameworkElement[] parts)
    {
        var side = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var part in parts)
        {
            part.Margin = new Thickness(8, 0, 0, 0);
            part.VerticalAlignment = VerticalAlignment.Center;
            side.Children.Add(part);
        }
        return side;
    }

    public static Button CreateTool(string glyph, string toolTip, Action execute)
    {
        var button = new Button { Content = glyph, ToolTip = toolTip, Style = (Style)Application.Current.FindResource("ToolButton") };
        button.Click += (_, _) => execute();
        return button;
    }
}
