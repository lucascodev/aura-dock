namespace AuraDock.UseCases.Shortcuts;

// Finds the shortcuts of Windows that Aura Dock answers with its own windows.
public sealed class ShortcutTracker
{
    private const int LeftWindows = 0x5B;
    private const int RightWindows = 0x5C;

    private static readonly Dictionary<(HeldModifiers Held, int Key), ShellShortcut> Shortcuts = new()
    {
        [(HeldModifiers.Windows, 'E')] = ShellShortcut.Files,
        [(HeldModifiers.Windows, 'I')] = ShellShortcut.Settings,
        [(HeldModifiers.Windows, 'A')] = ShellShortcut.QuickSettings,
        [(HeldModifiers.Windows, 'N')] = ShellShortcut.Notifications,
        [(HeldModifiers.Windows, 'S')] = ShellShortcut.Search,
        [(HeldModifiers.Control | HeldModifiers.Shift, 0x1B)] = ShellShortcut.TaskManager
    };

    private bool isWindowsAlone;
    private int? swallowedKey;

    public IReadOnlySet<ShellShortcut> Enabled { get; set; } = new HashSet<ShellShortcut>();

    public ShortcutMatch Track(int key, bool isDown, HeldModifiers held)
    {
        if (key is LeftWindows or RightWindows) return TrackWindows(isDown);
        // Releasing a key that was already held does not make a shortcut.
        if (isDown) isWindowsAlone = false;
        if (swallowedKey == key)
        {
            if (!isDown) swallowedKey = null;
            return new ShortcutMatch(null, true);
        }
        if (!isDown || !Shortcuts.TryGetValue((held, key), out var shortcut) || !Enabled.Contains(shortcut)) return default;
        swallowedKey = key;
        return new ShortcutMatch(shortcut, true);
    }

    private ShortcutMatch TrackWindows(bool isDown)
    {
        // A key that is held repeats only until another one is pressed, so this is always a press on its own.
        var wasAlone = isWindowsAlone;
        isWindowsAlone = isDown;
        return !isDown && wasAlone && Enabled.Contains(ShellShortcut.Launcher) ? new ShortcutMatch(ShellShortcut.Launcher, true) : default;
    }
}
