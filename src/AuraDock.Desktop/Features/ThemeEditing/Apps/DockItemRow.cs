using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing.Apps;

internal static class DockItemRow
{
    private const double IconSize = 30;

    public static FrameworkElement Create(string text, FrameworkElement icon, params UIElement[] actions)
    {
        var row = new DockPanel();
        foreach (var action in actions.Reverse())
        {
            DockPanel.SetDock(action, System.Windows.Controls.Dock.Right);
            row.Children.Add(action);
        }
        icon.Width = IconSize;
        icon.Height = IconSize;
        icon.Margin = new Thickness(0, 0, 10, 0);
        row.Children.Add(icon);
        row.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
        return row;
    }

    public static FrameworkElement CreateIcon(DockItemDefinition item, DockEntry? entry, ShellTheme theme, DockIconFactory icons) =>
        entry is null || item.Kind == DockEntryKind.Separator ? CreateGlyph(item.Kind == DockEntryKind.Separator ? "\uE738" : "\uE7BA") : icons.Create(entry, theme);

    public static Button CreateAction(string glyph, string toolTip, Action execute)
    {
        var button = new Button { Content = glyph, ToolTip = toolTip, Style = (Style)Application.Current.FindResource("ToolButton") };
        button.Click += (_, _) => execute();
        return button;
    }

    private static TextBlock CreateGlyph(string glyph) => new()
    {
        Text = glyph,
        FontFamily = GlyphText.Family,
        FontSize = 18,
        TextAlignment = TextAlignment.Center,
        Padding = new Thickness(0, 6, 0, 0),
        Opacity = 0.7
    };
}
