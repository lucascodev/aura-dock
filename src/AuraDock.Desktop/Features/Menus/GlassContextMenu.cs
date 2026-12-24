using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Menus;

internal static class GlassContextMenu
{
    private const double MinimumOpacity = 0.97;

    // A native context menu keeps the window underneath active, which popups that close on deactivation need.
    public static void Show(FrameworkElement owner, IEnumerable<MenuEntry> entries, ShellTheme theme)
    {
        var menu = new ContextMenu { Style = (Style)Application.Current.FindResource("GlassMenu"), PlacementTarget = owner };
        menu.Resources["MenuBack"] = ThemeColors.ToBrush(theme.Menu.BackgroundColor, Math.Max(MinimumOpacity, theme.Menu.BackgroundOpacity));
        menu.Resources["Ink"] = ThemeColors.ToBrush(theme.Menu.TextColor);
        menu.Resources["Accent"] = ThemeColors.ToBrush(theme.Appearance.AccentColor);
        foreach (var entry in entries)
        {
            if (entry.IsSeparator)
            {
                menu.Items.Add(new Separator { Style = (Style)Application.Current.FindResource("GlassMenuSeparator") });
                continue;
            }
            var item = new MenuItem { Header = entry.Text, Style = (Style)Application.Current.FindResource("GlassMenuItem") };
            item.Click += (_, _) => entry.Execute!();
            menu.Items.Add(item);
        }
        menu.IsOpen = true;
    }
}
