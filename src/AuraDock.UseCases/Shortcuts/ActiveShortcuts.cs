using AuraDock.Domain.Theming.Launcher;
using AuraDock.Domain.Theming;

namespace AuraDock.UseCases.Shortcuts;

public static class ActiveShortcuts
{
    // A shortcut stays with Windows when it is turned off or when the panel it opens is.
    public static IReadOnlyDictionary<KeyCombination, ShellShortcut> Get(ShellTheme theme) =>
        ShortcutKeyMap.Get(theme).Where(item => IsActive(item.Shortcut, theme)).ToDictionary(item => item.Keys, item => item.Shortcut);

    private static bool IsActive(ShellShortcut shortcut, ShellTheme theme)
    {
        var keys = theme.Shortcuts;
        return shortcut switch
        {
            ShellShortcut.Launcher => keys.Launcher && (theme.Launcher.Enabled || keys.WindowsKeyOpens == LauncherTarget.Overview),
            ShellShortcut.Apps => keys.Launcher && theme.Launcher.Enabled,
            ShellShortcut.Search => keys.Search && theme.Launcher is { Enabled: true, ShowSearch: true },
            ShellShortcut.Files => keys.Files,
            ShellShortcut.Settings => keys.Settings,
            ShellShortcut.Terminal => keys.Terminal,
            ShellShortcut.QuickSettings => keys.QuickSettings && theme.Panels.Enabled,
            ShellShortcut.Notifications => keys.Notifications && theme.Panels.Enabled,
            ShellShortcut.TaskManager => keys.TaskManager,
            ShellShortcut.ToggleDock or ShellShortcut.Lock or ShellShortcut.ScreenCapture => keys.System,
            >= ShellShortcut.DockApp1 and <= ShellShortcut.DockApp9 => keys.DockApps,
            _ => keys.WindowControl
        };
    }
}
