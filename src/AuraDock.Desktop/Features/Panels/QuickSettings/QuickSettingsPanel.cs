using System.Windows;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal static class QuickSettingsPanel
{
    private const double Padding = 10;
    private const double PillPadding = 14;

    public static FrameworkElement Create(ShellTheme theme, QuickSettingsServices services, IReadOnlyList<(string Text, Action Execute)> powerActions, Action close) =>
        new PopupSurface(new QuickSettingsView(theme, services, powerActions, close) { Width = theme.Panels.Width - (2 * (theme.Panels.Tiles == TileStyle.Pills ? PillPadding : Padding)) }, theme, theme.Panels.Tiles == TileStyle.Pills ? PillPadding : Padding);
}
