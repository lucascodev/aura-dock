using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Features.Launcher;

internal static class LauncherTile
{
    private const double ListIconSize = 30;
    private const double LargestRadius = 12;

    public static HoverButton Create(InstalledApp app, ShellTheme theme, PopupBrushes brushes, IconLoader icons, Action open)
    {
        var isList = theme.Launcher.Layout == LauncherLayout.List;
        var size = isList ? ListIconSize : theme.Launcher.IconSize;
        var usesTiles = theme.Appearance.IconStyle != IconStyle.Original;
        var icon = new ContentControl { Width = size, Height = size, Focusable = false };
        if (OwnApps.Find(app.Target) is { } own) icon.Content = IconTileFactory.CreateOwn(own, theme);
        else icons.Load(app.Target, theme.Appearance, artwork => icon.Content = IconTileFactory.Create(artwork, theme, usesTiles));

        var label = new TextBlock
        {
            Text = app.Name,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            TextAlignment = isList ? TextAlignment.Left : TextAlignment.Center,
            Margin = isList ? new Thickness(12, 0, 0, 0) : new Thickness(0, 6, 0, 0),
            FontSize = isList ? 14 : 13
        };

        var content = new DockPanel { Margin = isList ? new Thickness(10, 5, 10, 5) : new Thickness(6, 9, 6, 9) };
        DockPanel.SetDock(icon, isList ? System.Windows.Controls.Dock.Left : System.Windows.Controls.Dock.Top);
        content.Children.Add(icon);
        content.Children.Add(label);
        return new HoverButton(content, Brushes.Transparent, brushes.FillHover, Math.Min(LargestRadius, theme.Menu.CornerRadius), open) { ToolTip = app.Name };
    }
}
