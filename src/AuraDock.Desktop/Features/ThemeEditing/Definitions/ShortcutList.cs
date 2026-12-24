using AuraDock.Domain.Theming;
using AuraDock.UseCases.Shortcuts;

namespace AuraDock.Desktop.Features.ThemeEditing.Definitions;

internal static class ShortcutList
{
    public static IReadOnlyList<(string Name, string Value)> Get(ShellTheme theme)
    {
        var active = ActiveShortcuts.Get(theme);
        return ShortcutKeyMap.Get(theme)
            .Where(item => active.ContainsKey(item.Keys) && item.Shortcut is <= ShellShortcut.DockApp1)
            .GroupBy(item => GetName(item.Shortcut), item => GetKeys(item.Keys, item.Shortcut))
            .Select(group => (group.Key, string.Join(", ", group)))
            .ToList();
    }

    private static string GetKeys(KeyCombination keys, ShellShortcut shortcut) =>
        shortcut == ShellShortcut.DockApp1 ? $"{KeyCombinationText.Get(keys)}…9" : KeyCombinationText.Get(keys);

    private static string GetName(ShellShortcut shortcut) => shortcut switch
    {
        ShellShortcut.Launcher => T("What the Windows key opens"),
        ShellShortcut.Apps => "Apps",
        ShellShortcut.Overview => T("Activities"),
        ShellShortcut.Search => T("Search"),
        ShellShortcut.Files => T("Files"),
        ShellShortcut.Settings => T("Settings"),
        ShellShortcut.Terminal => "Terminal",
        ShellShortcut.TaskManager => T("Task Manager"),
        ShellShortcut.QuickSettings => T("Quick settings"),
        ShellShortcut.Notifications => T("Calendar and notifications"),
        ShellShortcut.Minimize => T("Minimize"),
        ShellShortcut.HideApp => T("Hide the app"),
        ShellShortcut.ToggleMaximize => T("Maximize or restore"),
        ShellShortcut.QuitApp => T("Close all windows"),
        ShellShortcut.ToggleDock => T("Hide or show the dock"),
        ShellShortcut.Lock => T("Lock screen", "action"),
        ShellShortcut.ScreenCapture => T("Take a screenshot"),
        _ => T("Apps of the dock")
    };
}
