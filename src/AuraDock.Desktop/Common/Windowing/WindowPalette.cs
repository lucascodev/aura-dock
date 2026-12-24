using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Common.Windowing;

internal static class WindowPalette
{
    public static void Apply(ResourceDictionary resources, ShellTheme theme)
    {
        var isDark = theme.Files.Mode == ColorMode.Dark;
        var ink = isDark ? "#FFFFFF" : "#1E1E22";
        var surface = isDark ? "#1F1F24" : "#FBFAF9";

        resources["Ink"] = ThemeColors.ToBrush(ink);
        resources["Surface"] = ThemeColors.ToBrush(surface, theme.Files.BackgroundOpacity);
        resources["SidebarFill"] = ThemeColors.ToBrush(ink, 0.05);
        resources["Fill"] = ThemeColors.ToBrush(ink, 0.1);
        resources["Divider"] = ThemeColors.ToBrush(ink, 0.12);
        resources["Selection"] = ThemeColors.ToBrush(theme.Files.FolderColor, 0.42);
        resources["Accent"] = ThemeColors.ToBrush(theme.Appearance.AccentColor);
        resources["Folder"] = ThemeColors.ToBrush(theme.Files.FolderColor);
    }
}
