using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Preferences.Layout;

// What makes the window look like the settings of macOS or of GNOME.
internal sealed record PreferencesLook(double ContentWidth, double CardRadius, double LineInset, double SidebarRadius, bool HasColoredIcons, bool CentersTitle, bool HasAccount)
{
    private static readonly PreferencesLook Mac = new(680, 10, 16, 7, true, false, true);
    private static readonly PreferencesLook Gnome = new(600, 12, 0, 6, false, true, false);

    public static PreferencesLook For(ShellTheme theme) => theme.Style == ShellStyle.Gnome ? Gnome : Mac;

    public void Apply(ResourceDictionary resources, ShellTheme theme)
    {
        var isDark = theme.Files.Mode == ColorMode.Dark;
        resources["CardRadius"] = new CornerRadius(CardRadius);
        resources["CardLineInset"] = LineInset;
        resources["SidebarRadius"] = new CornerRadius(SidebarRadius);
        // On a light window a white card stands out more than a darker one.
        resources["Card"] = isDark ? ThemeColors.ToBrush("#FFFFFF", HasColoredIcons ? 0.055 : 0.08) : ThemeColors.ToBrush("#FFFFFF", 0.9);
        if (HasColoredIcons)
        {
            resources["SidebarSelection"] = ThemeColors.ToBrush(theme.Appearance.AccentColor);
            resources["SidebarSelectionInk"] = ThemeColors.ToBrush("#FFFFFF");
            if (!isDark) resources["Surface"] = ThemeColors.ToBrush("#F2F1F0", theme.Files.BackgroundOpacity);
            return;
        }
        resources["SidebarSelection"] = resources["Fill"];
        resources["SidebarSelectionInk"] = resources["Ink"];
        // GNOME does not use transparency in its windows.
        resources["Surface"] = ThemeColors.ToBrush(isDark ? "#222226" : "#FAFAFB");
        resources["SidebarFill"] = ThemeColors.ToBrush(isDark ? "#2E2E32" : "#EBEBED");
    }
}
