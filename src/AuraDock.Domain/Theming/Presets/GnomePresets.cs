using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Input;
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
            Magnify = false, IconSize = 48, IconSpacing = 5, CornerRadius = 28, EdgeDistance = 12,
            TintColor = "#38383B", TintOpacity = 1, IconShape = IconShape.None, LauncherAtEnd = true
        },
        Animation = new AnimationTheme { Launch = LaunchAnimation.None, Minimize = MinimizeAnimation.Scale, MinimizeDurationMs = 250, ZoomDurationMs = 220 },
        TopBar = new TopBarTheme
        {
            Height = 32, FontSize = 14, Background = BarBackground.Solid, BackgroundColor = "#000000", TextColor = "#FFFFFF",
            Menu = BarMenu.Activities, HotCorner = true, Clock = ClockPlacement.Center, DateFormat = BarDate.Day,
            ShowActiveApp = false, ShowSearch = false, ShowQuickSettings = false
        },
        Header = new HeaderTheme { Buttons = WindowButtonStyle.Symbols, BackgroundColor = "#2E2E32" },
        Menu = new MenuTheme { CornerRadius = 20, BackgroundColor = "#36363A", BackgroundOpacity = 1, RowPadding = 7 },
        Launcher = new LauncherTheme { Layout = LauncherLayout.FullScreen, Columns = 8, IconSize = 96, ShowPower = false },
        Panels = new PanelTheme { Width = 380, Layout = PanelLayout.SideBySide, Tiles = TileStyle.Pills, CornerRadius = 36, ShowFocusTimer = false },
        Files = new FilesTheme { BackgroundOpacity = 0.98, FolderColor = "#62A0EA", IconSize = 96 },
        Shortcuts = new ShortcutTheme { WindowsKeyOpens = LauncherTarget.Overview },
        Mouse = new MouseTheme { MiddleClick = DockMiddleClick.NewWindow, WheelChangesVolume = true }
    };

    // The bar and the dock stay dark in the light version too.
    public static ShellTheme CreateLight()
    {
        var dark = CreateDark();
        return dark with
        {
            Appearance = dark.Appearance with { BorderColor = "#000000" },
            Header = dark.Header with { BackgroundColor = "#FFFFFF" },
            Menu = dark.Menu with { BackgroundColor = "#FAFAFB", TextColor = "#2E2E32" },
            Files = dark.Files with { Mode = ColorMode.Light }
        };
    }

    // A dock on the left from top to bottom of the screen, always visible and with the color of the bar.
    public static ShellTheme CreateSideDock()
    {
        var dark = CreateDark();
        return dark with
        {
            Appearance = dark.Appearance with { AccentColor = "#E95420" },
            Dock = dark.Dock with { Position = DockPosition.Left, TintColor = dark.TopBar.BackgroundColor },
            Files = dark.Files with { FolderColor = "#E07A4F" }
        };
    }
}
