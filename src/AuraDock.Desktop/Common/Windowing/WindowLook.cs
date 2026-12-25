using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Desktop.Common.Windowing;

// The part of the theme that our own windows show.
internal sealed record WindowLook(ShellStyle Style, ColorMode Mode, double Opacity, string FolderColor, double IconSize, string AccentColor, string FontFamily, WindowButtonStyle Buttons)
{
    // Moving a control of the dock sends the theme many times per second, and the windows have nothing to change.
    public static bool IsSame(ShellTheme first, ShellTheme second) => From(first) == From(second);

    public static void Apply(Window window, ShellTheme theme)
    {
        WindowPalette.Apply(window.Resources, theme);
        window.FontFamily = new FontFamily(theme.Appearance.FontFamily);
        // Before that, the window applies it when it gets its handle.
        if (new WindowInteropHelper(window).Handle != 0) WindowGlass.Apply(window, theme.Files.Mode == ColorMode.Dark);
    }

    private static WindowLook From(ShellTheme theme) => new(
        theme.Style,
        theme.Files.Mode,
        theme.Files.BackgroundOpacity,
        theme.Files.FolderColor,
        theme.Files.IconSize,
        theme.Appearance.AccentColor,
        theme.Appearance.FontFamily,
        theme.Header.Buttons);
}
