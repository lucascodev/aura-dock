using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.DesktopArea;

internal sealed record DesktopActions(
    Action<Func<DesktopTheme, DesktopTheme>> EditSettings,
    Action<SettingsPage> OpenSettings,
    Action<string> OpenWindowsSettings,
    Action OpenWallpapers);
