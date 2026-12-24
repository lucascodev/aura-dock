using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Domain.Theming.Presets;

internal static class GnomePresets
{
    private const string Font = "Adwaita Sans, Inter, Segoe UI Variable Text, Segoe UI";

    public static ShellTheme CreateDark() => new()
    {
        Style = ShellStyle.Gnome,
        Appearance = new AppearanceTheme { FontFamily = Font, AccentColor = "#3584E4", BorderOpacity = 0.08, ShadowOpacity = 0.4 },
        Dock = new DockTheme
        {
            Magnify = false, IconSize = 48, IconSpacing = 5, CornerRadius = 22, EdgeDistance = 8,
            TintColor = "#2A2A2D", TintOpacity = 0.94, IconShape = IconShape.None, LauncherAtEnd = true
        },
        Animation = new AnimationTheme { Launch = LaunchAnimation.None, Minimize = MinimizeAnimation.Scale, MinimizeDurationMs = 250, ZoomDurationMs = 220 },
        TopBar = new TopBarTheme
        {
            Height = 32, FontSize = 14, Background = BarBackground.Solid, BackgroundColor = "#000000", TextColor = "#FFFFFF",
            Menu = BarMenu.Activities, HotCorner = true, Clock = ClockPlacement.Center,
            ShowActiveApp = false, ShowSearch = false, ShowQuickSettings = false
        },
        Header = new HeaderTheme { Buttons = WindowButtonStyle.Symbols, BackgroundColor = "#2E2E32" },
        Menu = new MenuTheme { CornerRadius = 16, BackgroundColor = "#36363A", BackgroundOpacity = 1, RowPadding = 7 },
        Launcher = new LauncherTheme { Columns = 8, IconSize = 84, ShowPower = false },
        Panels = new PanelTheme { Width = 380, Layout = PanelLayout.SideBySide, Tiles = TileStyle.Pills, ShowFocusTimer = false },
        Files = new FilesTheme { BackgroundOpacity = 0.98, FolderColor = "#62A0EA", IconSize = 84 },
        Shortcuts = new ShortcutTheme { WindowsKeyOpens = LauncherTarget.Overview }
    };

    // The bar stays black in the light version too.
    public static ShellTheme CreateLight()
    {
        var dark = CreateDark();
        return dark with
        {
            Appearance = dark.Appearance with { BorderColor = "#000000" },
            Dock = dark.Dock with { TintColor = "#EBEBED" },
            Header = dark.Header with { BackgroundColor = "#EBEBED" },
            Menu = dark.Menu with { BackgroundColor = "#FAFAFB", TextColor = "#2E2E32" },
            Files = dark.Files with { Mode = ColorMode.Light }
        };
    }

    // A dock on the left from top to bottom of the screen, always visible.
    public static ShellTheme CreateSideDock()
    {
        var dark = CreateDark();
        return dark with
        {
            Appearance = dark.Appearance with { AccentColor = "#E95420" },
            Dock = dark.Dock with { Position = DockPosition.Left },
            Files = dark.Files with { FolderColor = "#E07A4F" }
        };
    }
}
