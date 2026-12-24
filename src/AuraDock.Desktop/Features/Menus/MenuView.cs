using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Menus;

internal static class MenuView
{
    private const double OuterPadding = 5;
    private const double MinimumWidth = 230;

    public static FrameworkElement Create(IEnumerable<MenuEntry> entries, ShellTheme theme, Action close)
    {
        var brushes = new PopupBrushes(theme);
        var rows = new StackPanel { MinWidth = MinimumWidth };
        foreach (var entry in entries)
        {
            rows.Children.Add(entry.IsSeparator ? CreateSeparator(brushes) : CreateRow(entry, theme, brushes, close));
        }
        return new PopupSurface(rows, theme, OuterPadding);
    }

    private static Border CreateSeparator(PopupBrushes brushes) =>
        new() { Height = 1, Margin = new Thickness(10, 5, 10, 5), Background = brushes.Divider };

    private static HoverButton CreateRow(MenuEntry entry, ShellTheme theme, PopupBrushes brushes, Action close)
    {
        var content = new DockPanel { Margin = new Thickness(10, theme.Menu.RowPadding, 10, theme.Menu.RowPadding) };
        var gesture = new TextBlock { Text = entry.Gesture, Opacity = 0.6, Margin = new Thickness(28, 0, 0, 0) };
        DockPanel.SetDock(gesture, System.Windows.Controls.Dock.Right);
        content.Children.Add(gesture);
        content.Children.Add(new TextBlock { Text = entry.Text });

        return new HoverButton(content, System.Windows.Media.Brushes.Transparent, brushes.Accent, theme.Menu.CornerRadius - OuterPadding, () =>
        {
            close();
            entry.Execute!();
        });
    }
}
