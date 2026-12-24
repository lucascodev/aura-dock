using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Domain.Theming.Presets;

public static class ThemePresets
{
    // The first one is the default of the style.
    public static IReadOnlyList<ThemePreset> Get(ShellStyle style) => style switch
    {
        ShellStyle.Gnome => Gnome,
        ShellStyle.Kde => Kde,
        _ => Mac
    };

    private static IReadOnlyList<ThemePreset> Gnome { get; } =
    [
        new(T("GNOME dark"), GnomePresets.CreateDark()),
        new(T("GNOME light"), GnomePresets.CreateLight()),
        new(T("Side dock"), GnomePresets.CreateSideDock())
    ];

    private static IReadOnlyList<ThemePreset> Kde { get; } =
    [
        new(T("KDE light"), KdePresets.CreateLight()),
        new(T("KDE dark"), KdePresets.CreateDark()),
        new(T("Attached panel"), KdePresets.CreateAttached())
    ];

    private static IReadOnlyList<ThemePreset> Mac { get; } =
    [
        new(T("Glass"), new ShellTheme()),
        new(T("Classic"), CreateClassic()),
        new(T("Minimalist"), CreateMinimal()),
        new(T("Compact"), CreateCompact()),
        new(T("Light paper"), CreatePaper()),
        new(T("Phosphor"), CreatePhosphor()),
        new(T("Candy"), CreateCandy())
    ];

    public static ShellTheme Apply(ThemePreset preset, ShellTheme current) => preset.Theme with
    {
        Files = preset.Theme.Files with { Favorites = current.Files.Favorites, ShowHidden = current.Files.ShowHidden, ShowTransfers = current.Files.ShowTransfers }
    };

    private static ShellTheme CreateClassic() => new()
    {
        Dock = new DockTheme { CornerRadius = 16, EdgeDistance = 0, IconSize = 46, MagnifiedSize = 96, TintOpacity = 0.38, IconShape = IconShape.None },
        TopBar = new TopBarTheme { Background = BarBackground.Glass }
    };

    private static ShellTheme CreateMinimal() => new()
    {
        Dock = new DockTheme { Magnify = false, IconSize = 40, CornerRadius = 14, TintOpacity = 0.08, Indicator = IndicatorStyle.Line, ShowLabels = false, ShowRecycleBin = false },
        TopBar = new TopBarTheme { ShowNetworkAndSound = false, ShowSearch = false },
        Animation = new AnimationTheme { Launch = LaunchAnimation.Pulse },
        Launcher = new LauncherTheme { Layout = LauncherLayout.List }
    };

    private static ShellTheme CreateCompact() => new()
    {
        Dock = new DockTheme { IconSize = 34, MagnifiedSize = 56, IconSpacing = 2, CornerRadius = 12, EdgeDistance = 2 },
        TopBar = new TopBarTheme { Height = 24, FontSize = 12 },
        Launcher = new LauncherTheme { IconSize = 52 },
        Files = new FilesTheme { IconSize = 52 }
    };

    private static ShellTheme CreatePaper() => new()
    {
        Appearance = new AppearanceTheme { FontFamily = "Georgia", AccentColor = "#B5342A", BorderColor = "#D9B8AA", BorderOpacity = 0.9, ShadowOpacity = 0.18 },
        Dock = new DockTheme { TintOpacity = 0.78, CornerRadius = 10, IconShape = IconShape.Circle },
        TopBar = new TopBarTheme { Background = BarBackground.Solid, BackgroundColor = "#FFFFFF", TextColor = "#2A1218" },
        Menu = new MenuTheme { BackgroundColor = "#FFFFFF", BackgroundOpacity = 0.92, TextColor = "#2A1218", CornerRadius = 8 },
        Files = new FilesTheme { Mode = ColorMode.Light, BackgroundOpacity = 0.94, FolderColor = "#D9774F" }
    };

    private static ShellTheme CreatePhosphor() => new()
    {
        Appearance = new AppearanceTheme
        {
            FontFamily = "Consolas", AccentColor = "#1D8A3D", BorderColor = "#7DFFA0", BorderOpacity = 1, BorderThickness = 2,
            ShadowOpacity = 0, IconStyle = IconStyle.SingleColor, IconColor = "#1D8A3D"
        },
        Dock = new DockTheme { TintColor = "#06120A", TintOpacity = 0.92, CornerRadius = 0, Indicator = IndicatorStyle.Line },
        Animation = new AnimationTheme { Launch = LaunchAnimation.Pulse },
        TopBar = new TopBarTheme { Background = BarBackground.Solid, BackgroundColor = "#06120A", TextColor = "#7DFFA0" },
        Menu = new MenuTheme { BackgroundColor = "#06120A", BackgroundOpacity = 0.94, TextColor = "#7DFFA0", CornerRadius = 0, Entrance = PopupEntrance.None },
        Launcher = new LauncherTheme { Layout = LauncherLayout.List },
        Panels = new PanelTheme { Today = DayMarker.Square },
        Files = new FilesTheme { FolderColor = "#1D8A3D" }
    };

    private static ShellTheme CreateCandy() => new()
    {
        Appearance = new AppearanceTheme { AccentColor = "#118AB2", BorderOpacity = 1, BorderThickness = 3 },
        Dock = new DockTheme { TintColor = "#FFD166", TintOpacity = 0.85, CornerRadius = 34, MagnifiedSize = 104, IconShape = IconShape.Circle },
        Animation = new AnimationTheme { Launch = LaunchAnimation.Spin, BounceHeight = 44 },
        TopBar = new TopBarTheme { Background = BarBackground.Solid, BackgroundColor = "#FF5D8F" },
        Menu = new MenuTheme { BackgroundColor = "#FF5D8F", BackgroundOpacity = 0.88, CornerRadius = 24 },
        Files = new FilesTheme { FolderColor = "#FF5D8F" }
    };
}
