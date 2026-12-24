namespace AuraDock.UseCases.Shortcuts;

// A swallowed key does not reach Windows, even when it does not start anything.
public readonly record struct ShortcutMatch(ShellShortcut? Shortcut, bool IsSwallowed);
