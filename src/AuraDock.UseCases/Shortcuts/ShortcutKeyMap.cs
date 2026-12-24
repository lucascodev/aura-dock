using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Input;

namespace AuraDock.UseCases.Shortcuts;

// The keys each system has out of the box. The Windows key stands for Command on a Mac, and Alt for Option.
public static class ShortcutKeyMap
{
    private const HeldModifiers Win = HeldModifiers.Windows;
    private const HeldModifiers Ctrl = HeldModifiers.Control;
    private const HeldModifiers Alt = HeldModifiers.Alt;
    private const HeldModifiers Shift = HeldModifiers.Shift;

    private static readonly IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> Common =
    [
        (KeyCombination.WindowsAlone, ShellShortcut.Launcher),
        (new(Win, 'E'), ShellShortcut.Files),
        (new(Win, 'I'), ShellShortcut.Settings),
        (new(Ctrl | Shift, KeyCode.Escape), ShellShortcut.TaskManager),
        .. Enumerable.Range(0, 9).Select(index => (new KeyCombination(Win, '1' + index), ShellShortcut.DockApp1 + index))
    ];

    private static readonly IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> Windows =
    [
        .. Common,
        (new(Win, 'A'), ShellShortcut.QuickSettings),
        (new(Win, 'N'), ShellShortcut.Notifications),
        (new(Win, 'S'), ShellShortcut.Search)
    ];

    // Control+Up belongs to spreadsheets and text editors on Windows, so Mission Control also asks for the Windows key.
    private static readonly IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> Mac =
    [
        .. Windows,
        (new(Win, KeyCode.Space), ShellShortcut.Search),
        (new(Win | Ctrl, KeyCode.Up), ShellShortcut.Overview),
        (new(Win, 'M'), ShellShortcut.Minimize),
        (new(Win, 'H'), ShellShortcut.HideApp),
        (new(Win, 'Q'), ShellShortcut.QuitApp),
        (new(Win | Ctrl, 'F'), ShellShortcut.ToggleMaximize),
        (new(Win | Alt, 'D'), ShellShortcut.ToggleDock),
        (new(Win | Alt, KeyCode.Escape), ShellShortcut.TaskManager),
        (new(Win | Ctrl, 'Q'), ShellShortcut.Lock),
        (new(Win | Shift, '3'), ShellShortcut.ScreenCapture),
        (new(Win | Shift, '4'), ShellShortcut.ScreenCapture),
        (new(Win | Shift, '5'), ShellShortcut.ScreenCapture)
    ];

    // Super+V also opens the notifications there, but on Windows it is the only way to the clipboard history.
    private static readonly IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> Gnome =
    [
        .. Common,
        (new(Win, 'A'), ShellShortcut.Apps),
        (new(Win, 'S'), ShellShortcut.QuickSettings),
        (new(Win, 'N'), ShellShortcut.Notifications),
        (new(Win, 'M'), ShellShortcut.Notifications),
        (new(Win, 'H'), ShellShortcut.Minimize),
        (new(Alt, KeyCode.F2), ShellShortcut.Search),
        (new(Ctrl | Alt, 'T'), ShellShortcut.Terminal)
    ];

    // Meta+Esc opens the system monitor there, but on Windows it closes the magnifier.
    private static readonly IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> Kde =
    [
        .. Windows,
        (new(Win, 'W'), ShellShortcut.Overview),
        (new(Win, KeyCode.PageUp), ShellShortcut.ToggleMaximize),
        (new(Win, KeyCode.PageDown), ShellShortcut.Minimize),
        (new(Alt, KeyCode.Space), ShellShortcut.Search),
        (new(Alt, KeyCode.F2), ShellShortcut.Search),
        (new(Ctrl | Alt, 'T'), ShellShortcut.Terminal)
    ];

    public static IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> Get(ShellTheme theme) => theme.Shortcuts.Keys switch
    {
        ShortcutKeys.Mac => Mac,
        ShortcutKeys.Gnome => Gnome,
        ShortcutKeys.Kde => Kde,
        ShortcutKeys.Windows => Windows,
        _ => GetOfStyle(theme.Style)
    };

    private static IReadOnlyList<(KeyCombination Keys, ShellShortcut Shortcut)> GetOfStyle(ShellStyle style) => style switch
    {
        ShellStyle.Gnome => Gnome,
        ShellStyle.Kde => Kde,
        _ => Mac
    };
}
