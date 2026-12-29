using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Menus;

internal static class MenuView
{
    private const double OuterPadding = 5;
    private const double MinimumWidth = 230;
    private const double MaximumTextWidth = 360;
    private const double MaximumShareOfScreen = 0.85;
    private const double CircleSize = 16;
    private const string CheckGlyph = "\uE73E";

    public static FrameworkElement Create(IEnumerable<MenuEntry> entries, ShellTheme theme, Action close)
    {
        var brushes = new PopupBrushes(theme);
        var rows = new StackPanel { MinWidth = MinimumWidth };
        foreach (var entry in entries)
        {
            rows.Children.Add(CreateElement(entry, theme, brushes, close));
        }
        // A long list, such as the one of the templates, does not leave the screen.
        var scroll = new ScrollViewer { Content = rows, MaxHeight = PrimaryScreen.WorkArea.Height * MaximumShareOfScreen, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false };
        return new PopupSurface(scroll, theme, OuterPadding);
    }

    private static FrameworkElement CreateElement(MenuEntry entry, ShellTheme theme, PopupBrushes brushes, Action close)
    {
        if (entry.IsSeparator) return CreateSeparator(brushes);
        return entry.Choices.Count > 0 ? CreateChoices(entry.Choices, brushes, close) : CreateRow(entry, theme, brushes, close);
    }

    private static StackPanel CreateChoices(IReadOnlyList<MenuChoice> choices, PopupBrushes brushes, Action close)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 3, 6, 3) };
        foreach (var choice in choices)
        {
            var circle = new Border { Width = CircleSize, Height = CircleSize, CornerRadius = new CornerRadius(CircleSize / 2), Background = choice.Color, Margin = new Thickness(5) };
            if (choice.IsChosen) circle.Child = new TextBlock { Text = CheckGlyph, FontFamily = GlyphText.Family, FontSize = 10, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(new HoverButton(circle, Brushes.Transparent, brushes.Fill, CircleSize, () => Run(choice.Execute, close)) { ToolTip = choice.Name });
        }
        return row;
    }

    private static Border CreateSeparator(PopupBrushes brushes) =>
        new() { Height = 1, Margin = new Thickness(10, 5, 10, 5), Background = brushes.Divider };

    private static HoverButton CreateRow(MenuEntry entry, ShellTheme theme, PopupBrushes brushes, Action close)
    {
        var content = new DockPanel { Margin = new Thickness(10, theme.Menu.RowPadding, 10, theme.Menu.RowPadding) };
        var gesture = new TextBlock { Text = entry.Gesture, Opacity = 0.6, Margin = new Thickness(28, 0, 0, 0) };
        DockPanel.SetDock(gesture, System.Windows.Controls.Dock.Right);
        content.Children.Add(gesture);
        content.Children.Add(new TextBlock { Text = entry.Text, MaxWidth = MaximumTextWidth, TextTrimming = TextTrimming.CharacterEllipsis });

        return new HoverButton(content, Brushes.Transparent, brushes.Accent, theme.Menu.CornerRadius - OuterPadding, () => Run(entry.Execute!, close));
    }

    private static void Run(Action execute, Action close)
    {
        close();
        execute();
    }
}
