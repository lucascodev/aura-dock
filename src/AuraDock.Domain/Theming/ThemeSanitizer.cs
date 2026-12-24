using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Input;
using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Domain.Theming;

public static class ThemeSanitizer
{
    public static ShellTheme Sanitize(ShellTheme theme) => theme with
    {
        Appearance = Sanitize(theme.Appearance ?? new AppearanceTheme()),
        Dock = Sanitize(theme.Dock ?? new DockTheme()),
        Animation = Sanitize(theme.Animation ?? new AnimationTheme()),
        TopBar = Sanitize(theme.TopBar ?? new TopBarTheme()),
        Header = Sanitize(theme.Header ?? new HeaderTheme()),
        Menu = Sanitize(theme.Menu ?? new MenuTheme()),
        Launcher = Sanitize(theme.Launcher ?? new LauncherTheme()),
        Shortcuts = theme.Shortcuts ?? new ShortcutTheme(),
        Mouse = theme.Mouse ?? new MouseTheme(),
        Panels = Sanitize(theme.Panels ?? new PanelTheme()),
        Desktop = Sanitize(theme.Desktop ?? new DesktopTheme()),
        Files = Sanitize(theme.Files ?? new FilesTheme())
    };

    private static AppearanceTheme Sanitize(AppearanceTheme theme) => theme with
    {
        AccentColor = ColorOr(theme.AccentColor, "#E4572E"),
        BorderColor = ColorOr(theme.BorderColor, "#FFFFFF"),
        IconColor = ColorOr(theme.IconColor, "#C93F2B"),
        BorderThickness = Math.Clamp(theme.BorderThickness, 0, 6),
        BorderOpacity = Math.Clamp(theme.BorderOpacity, 0, 1),
        ShadowOpacity = Math.Clamp(theme.ShadowOpacity, 0, 1)
    };

    private static DockTheme Sanitize(DockTheme theme) => theme with
    {
        IconSize = Math.Clamp(theme.IconSize, 20, 96),
        MagnifiedSize = Math.Clamp(theme.MagnifiedSize, 20, 160),
        MagnifyRadius = Math.Clamp(theme.MagnifyRadius, 40, 400),
        IconSpacing = Math.Clamp(theme.IconSpacing, 0, 30),
        CornerRadius = Math.Clamp(theme.CornerRadius, 0, 60),
        EdgeDistance = Math.Clamp(theme.EdgeDistance, 0, 60),
        Blur = Math.Clamp(theme.Blur, 0, 100),
        TintColor = ColorOr(theme.TintColor, "#FFFFFF"),
        TintOpacity = Math.Clamp(theme.TintOpacity, 0, 1)
    };

    private static AnimationTheme Sanitize(AnimationTheme theme) => theme with
    {
        BounceHeight = Math.Clamp(theme.BounceHeight, 0, 80),
        Repetitions = Math.Clamp(theme.Repetitions, 1, 10),
        RepetitionDurationMs = Math.Clamp(theme.RepetitionDurationMs, 100, 3000),
        MagnifySmoothingMs = Math.Clamp(theme.MagnifySmoothingMs, 0, 500),
        MinimizeDurationMs = Math.Clamp(theme.MinimizeDurationMs, 100, 2000),
        ZoomDurationMs = Math.Clamp(theme.ZoomDurationMs, 80, 1000)
    };

    private static TopBarTheme Sanitize(TopBarTheme theme) => theme with
    {
        HiddenTrayApps = theme.HiddenTrayApps ?? [],
        Height = Math.Clamp(theme.Height, 20, 60),
        FontSize = Math.Clamp(theme.FontSize, 9, 24),
        BackgroundColor = ColorOr(theme.BackgroundColor, "#1C1C20"),
        TextColor = ColorOr(theme.TextColor, TopBarTheme.AutomaticColor)
    };

    private static HeaderTheme Sanitize(HeaderTheme theme) => theme with
    {
        BackgroundColor = ColorOr(theme.BackgroundColor, HeaderTheme.AutomaticColor),
        TextColor = ColorOr(theme.TextColor, HeaderTheme.AutomaticColor),
        FontSize = Math.Clamp(theme.FontSize, 9, 18),
        ExcludedApps = theme.ExcludedApps ?? []
    };

    private static MenuTheme Sanitize(MenuTheme theme) => theme with
    {
        CornerRadius = Math.Clamp(theme.CornerRadius, 0, 40),
        BackgroundColor = ColorOr(theme.BackgroundColor, "#2B2B30"),
        BackgroundOpacity = Math.Clamp(theme.BackgroundOpacity, 0.05, 1),
        TextColor = ColorOr(theme.TextColor, "#FFFFFF"),
        RowPadding = Math.Clamp(theme.RowPadding, 0, 24),
        EntranceDurationMs = Math.Clamp(theme.EntranceDurationMs, 0, 1500)
    };

    private static LauncherTheme Sanitize(LauncherTheme theme) => theme with
    {
        Columns = Math.Clamp(theme.Columns, 2, 14),
        IconSize = Math.Clamp(theme.IconSize, 24, 140),
        Blur = Math.Clamp(theme.Blur, 0, 100)
    };

    private static PanelTheme Sanitize(PanelTheme theme) => theme with
    {
        CornerRadius = theme.CornerRadius is { } radius ? Math.Clamp(radius, 0, 40) : null,
        Width = Math.Clamp(theme.Width, 270, 600),
        QuickSettingsColumns = Math.Clamp(theme.QuickSettingsColumns, 1, 6)
    };

    private static DesktopTheme Sanitize(DesktopTheme theme) => theme with
    {
        IconSize = Math.Clamp(theme.IconSize, 32, 128),
        FontSize = Math.Clamp(theme.FontSize, 9, 20),
        Spacing = Math.Clamp(theme.Spacing, 0, 60),
        TextColor = ColorOr(theme.TextColor, "#FFFFFF")
    };

    private static FilesTheme Sanitize(FilesTheme theme) => theme with
    {
        BackgroundOpacity = Math.Clamp(theme.BackgroundOpacity, 0.2, 1),
        FolderColor = ColorOr(theme.FolderColor, "#3FA2F7"),
        IconSize = Math.Clamp(theme.IconSize, 32, 160),
        Favorites = theme.Favorites ?? []
    };

    private static string ColorOr(string? value, string fallback)
    {
        var isHexColor = value is { Length: 7 } && value[0] == '#' && value.Skip(1).All(char.IsAsciiHexDigit);
        return isHexColor ? value! : fallback;
    }
}
