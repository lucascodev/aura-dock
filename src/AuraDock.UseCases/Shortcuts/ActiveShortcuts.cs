using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming;

namespace AuraDock.UseCases.Shortcuts;

public static class ActiveShortcuts
{
    // A shortcut stays with Windows when it is turned off or when the panel it opens is.
    public static IReadOnlySet<ShellShortcut> Get(ShellTheme theme)
    {
        var keys = theme.Shortcuts;
        (ShellShortcut Shortcut, bool IsActive)[] all =
        [
            (ShellShortcut.Launcher, keys.Launcher && (theme.Launcher.Enabled || keys.WindowsKeyOpens == LauncherTarget.Overview)),
            (ShellShortcut.Search, keys.Search && theme.Launcher is { Enabled: true, ShowSearch: true }),
            (ShellShortcut.Files, keys.Files),
            (ShellShortcut.Settings, keys.Settings),
            (ShellShortcut.QuickSettings, keys.QuickSettings && theme.Panels.Enabled),
            (ShellShortcut.Notifications, keys.Notifications && theme.Panels.Enabled),
            (ShellShortcut.TaskManager, keys.TaskManager)
        ];
        return all.Where(item => item.IsActive).Select(item => item.Shortcut).ToHashSet();
    }
}
