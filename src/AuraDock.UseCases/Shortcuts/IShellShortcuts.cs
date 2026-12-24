namespace AuraDock.UseCases.Shortcuts;

public interface IShellShortcuts : IDisposable
{
    // Raised outside the interface thread, in place of what Windows would open.
    event Action<ShellShortcut>? Pressed;
    void Apply(IReadOnlyDictionary<KeyCombination, ShellShortcut> keys);
}
