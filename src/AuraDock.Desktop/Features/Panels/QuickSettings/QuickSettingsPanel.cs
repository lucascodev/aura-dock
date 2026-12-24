using System.Windows;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal static class QuickSettingsPanel
{
    private const double Padding = 10;
    private const double PillPadding = 14;

    public static FrameworkElement Create(ShellTheme theme, QuickSettingsServices services, IReadOnlyList<(string Text, Action Execute)> powerActions, Action close)
    {
        var view = new QuickSettingsView(theme, services, powerActions, close);
        if (theme.Panels.Tiles == TileStyle.Modules)
        {
            view.Width = ModuleGrid.TotalWidth;
            view.Margin = new Thickness(PopupSurface.ShadowRoom);
            return view;
        }
        var padding = theme.Panels.Tiles == TileStyle.Pills ? PillPadding : Padding;
        view.Width = theme.Panels.Width - (2 * padding);
        return new PopupSurface(view, theme, padding, theme.Panels.CornerRadius);
    }
}
