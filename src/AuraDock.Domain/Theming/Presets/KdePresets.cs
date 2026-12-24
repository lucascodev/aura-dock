using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming.Input;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Domain.Theming.Presets;

// One floating panel at the bottom, with the menu, the apps, the tray and the clock.
internal static class KdePresets
{
    private const string Font = "Noto Sans, Segoe UI Variable Text, Segoe UI";
    private const string DarkWindow = "#202326";
    private const string DarkText = "#FCFCFC";

    public static ShellTheme CreateLight() => new()
    {
        Style = ShellStyle.Kde,
        Appearance = new AppearanceTheme { FontFamily = Font, AccentColor = "#3DAEE9", BorderColor = "#232629", BorderOpacity = 0.2, ShadowOpacity = 0.3 },
        Dock = new DockTheme
        {
            Magnify = false, IconSize = 28, IconSpacing = 10, CornerRadius = 5, EdgeDistance = 8,
            TintColor = "#EFF0F1", TintOpacity = 0.85, IconShape = IconShape.None, Indicator = IndicatorStyle.Highlight,
            ShowMinimizedWindows = false, ShowRecycleBin = false
        },
        Animation = new AnimationTheme { Launch = LaunchAnimation.Pulse, Minimize = MinimizeAnimation.Scale, MinimizeDurationMs = 250, ZoomDurationMs = 200 },
        TopBar = new TopBarTheme
        {
            Placement = BarPlacement.WithDock, HotCorner = true, FontSize = 13, BackgroundColor = "#EFF0F1", Background = BarBackground.Solid,
            DateFormat = BarDate.Numbers, ShowActiveApp = false, ShowSearch = false, ShowQuickSettings = false
        },
        Header = new HeaderTheme { Buttons = WindowButtonStyle.Arrows, BackgroundColor = "#DEE0E2" },
        Menu = new MenuTheme { CornerRadius = 5, BackgroundColor = "#EFF0F1", BackgroundOpacity = 0.92, TextColor = "#232629", RowPadding = 5, Entrance = PopupEntrance.Fade },
        Launcher = new LauncherTheme { Layout = LauncherLayout.Menu, Columns = 4, IconSize = 48 },
        Panels = new PanelTheme { Width = 380, Layout = PanelLayout.SideBySide, Tiles = TileStyle.Cards, Today = DayMarker.Square, ShowFocusTimer = false },
        Files = new FilesTheme { Mode = ColorMode.Light, BackgroundOpacity = 1, FolderColor = "#3DAEE9", IconSize = 64 },
        Mouse = new MouseTheme { MiddleClick = DockMiddleClick.NewWindow, ClickMinimizes = true, WheelChangesVolume = true }
    };

    public static ShellTheme CreateDark()
    {
        var light = CreateLight();
        return light with
        {
            Appearance = light.Appearance with { BorderColor = DarkText },
            Dock = light.Dock with { TintColor = DarkWindow },
            TopBar = light.TopBar with { BackgroundColor = DarkWindow },
            Header = light.Header with { BackgroundColor = "#292C30" },
            Menu = light.Menu with { BackgroundColor = DarkWindow, TextColor = DarkText },
            Files = light.Files with { Mode = ColorMode.Dark }
        };
    }

    // The panel touches the edges of the screen.
    public static ShellTheme CreateAttached()
    {
        var dark = CreateDark();
        return dark with { Dock = dark.Dock with { EdgeDistance = 0, CornerRadius = 0, TintOpacity = 0.96 } };
    }
}
