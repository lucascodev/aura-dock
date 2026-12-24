using System.Windows;
using System.Windows.Controls;

namespace AuraDock.Desktop.Common.Controls;

internal static class SettingRow
{
    public static Border Create(string label, string note, UIElement? side, UIElement? below)
    {
        var header = new DockPanel();
        if (side is FrameworkElement element)
        {
            element.VerticalAlignment = VerticalAlignment.Center;
            DockPanel.SetDock(element, System.Windows.Controls.Dock.Right);
            header.Children.Add(element);
        }

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        texts.Children.Add(new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap });
        if (note.Length > 0) texts.Children.Add(new TextBlock { Text = note, FontSize = 12, Opacity = 0.65, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap });
        header.Children.Add(texts);

        var rows = new StackPanel();
        rows.Children.Add(header);
        if (below is not null) rows.Children.Add(below);

        var row = new Border { Child = rows, Padding = new Thickness(0, 12, 0, 12), BorderThickness = new Thickness(0, 0, 0, 1) };
        row.SetResourceReference(Border.BorderBrushProperty, "Divider");
        return row;
    }
}
