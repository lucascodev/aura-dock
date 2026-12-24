namespace AuraDock.UseCases.Shortcuts;

// Finds the shortcuts that Aura Dock answers in place of Windows.
public sealed class ShortcutTracker
{
    private const int LeftWindows = 0x5B;
    private const int RightWindows = 0x5C;

    private bool isWindowsAlone;
    private int? swallowedKey;

    public IReadOnlyDictionary<KeyCombination, ShellShortcut> Keys { get; set; } = new Dictionary<KeyCombination, ShellShortcut>();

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
        if (!isDown || !Keys.TryGetValue(new KeyCombination(held, key), out var shortcut)) return default;
        swallowedKey = key;
        return new ShortcutMatch(shortcut, true);
    }

    private ShortcutMatch TrackWindows(bool isDown)
    {
        // A key that is held repeats only until another one is pressed, so this is always a press on its own.
        var wasAlone = isWindowsAlone;
        isWindowsAlone = isDown;
        return !isDown && wasAlone && Keys.TryGetValue(KeyCombination.WindowsAlone, out var shortcut) ? new ShortcutMatch(shortcut, true) : default;
    }
}
