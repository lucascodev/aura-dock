using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Preferences.Layout;

// What makes the window look like the settings of macOS, of GNOME or of KDE.
internal sealed record PreferencesLook(double ContentWidth, double CardRadius, double LineInset, double SidebarRadius, bool HasColoredIcons, bool CentersTitle, bool HasAccount, bool SelectsWithAccent, OpaqueSurfaces? Surfaces = null)
{
    private static readonly PreferencesLook Mac = new(680, 10, 16, 7, true, false, true, true);
    private static readonly PreferencesLook Gnome = new(600, 12, 0, 6, false, true, false, false, new OpaqueSurfaces("#222226", "#2E2E32", "#FAFAFB", "#EBEBED"));
    private static readonly PreferencesLook Kde = new(640, 5, 0, 5, false, false, false, true, new OpaqueSurfaces("#202326", "#292C30", "#EFF0F1", "#FFFFFF"));

    public static PreferencesLook For(ShellTheme theme) => theme.Style switch
    {
        ShellStyle.Gnome => Gnome,
        ShellStyle.Kde => Kde,
        _ => Mac
    };

    public void Apply(ResourceDictionary resources, ShellTheme theme)
    {
        var isDark = theme.Files.Mode == ColorMode.Dark;
        resources["CardRadius"] = new CornerRadius(CardRadius);
        resources["CardLineInset"] = LineInset;
        resources["SidebarRadius"] = new CornerRadius(SidebarRadius);
        // On a light window a white card stands out more than a darker one.
        resources["Card"] = isDark ? ThemeColors.ToBrush("#FFFFFF", HasColoredIcons ? 0.055 : 0.08) : ThemeColors.ToBrush("#FFFFFF", 0.9);
        if (SelectsWithAccent)
        {
            resources["SidebarSelection"] = ThemeColors.ToBrush(theme.Appearance.AccentColor);
            resources["SidebarSelectionInk"] = ThemeColors.ToBrush("#FFFFFF");
            if (!isDark) resources["Surface"] = ThemeColors.ToBrush("#F2F1F0", theme.Files.BackgroundOpacity);
        }
        else
        {
            resources["SidebarSelection"] = resources["Fill"];
            resources["SidebarSelectionInk"] = resources["Ink"];
        }
        if (Surfaces is null) return;
        // GNOME and KDE do not use transparency in their windows.
        resources["Surface"] = ThemeColors.ToBrush(isDark ? Surfaces.DarkWindow : Surfaces.LightWindow);
        resources["SidebarFill"] = ThemeColors.ToBrush(isDark ? Surfaces.DarkSidebar : Surfaces.LightSidebar);
    }
}
