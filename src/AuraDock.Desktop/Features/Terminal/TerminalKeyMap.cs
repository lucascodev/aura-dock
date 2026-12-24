using System.Windows.Input;
using AuraDock.UseCases.Terminal.Keys;

namespace AuraDock.Desktop.Features.Terminal;

internal static class TerminalKeyMap
{
    private static readonly Dictionary<Key, TerminalKey> Keys = new()
    {
        [Key.Up] = TerminalKey.Up, [Key.Down] = TerminalKey.Down, [Key.Right] = TerminalKey.Right, [Key.Left] = TerminalKey.Left,
        [Key.Home] = TerminalKey.Home, [Key.End] = TerminalKey.End, [Key.Insert] = TerminalKey.Insert, [Key.Delete] = TerminalKey.Delete,
        [Key.PageUp] = TerminalKey.PageUp, [Key.PageDown] = TerminalKey.PageDown,
        [Key.Enter] = TerminalKey.Enter, [Key.Tab] = TerminalKey.Tab, [Key.Back] = TerminalKey.Backspace, [Key.Escape] = TerminalKey.Escape,
        [Key.F1] = TerminalKey.F1, [Key.F2] = TerminalKey.F2, [Key.F3] = TerminalKey.F3, [Key.F4] = TerminalKey.F4, [Key.F5] = TerminalKey.F5, [Key.F6] = TerminalKey.F6,
        [Key.F7] = TerminalKey.F7, [Key.F8] = TerminalKey.F8, [Key.F9] = TerminalKey.F9, [Key.F10] = TerminalKey.F10, [Key.F11] = TerminalKey.F11, [Key.F12] = TerminalKey.F12
    };

    public static TerminalKey? Find(Key key) => Keys.TryGetValue(key, out var found) ? found : null;

    public static KeyModifiers Convert(ModifierKeys modifiers) =>
        (modifiers.HasFlag(ModifierKeys.Shift) ? KeyModifiers.Shift : 0)
        | (modifiers.HasFlag(ModifierKeys.Alt) ? KeyModifiers.Alt : 0)
        | (modifiers.HasFlag(ModifierKeys.Control) ? KeyModifiers.Control : 0);

    // Letters that act as a command together with Ctrl or Alt.
    public static char? GetLetter(Key key) => key switch
    {
        >= Key.A and <= Key.Z => (char)('a' + (key - Key.A)),
        Key.Space => ' ',
        _ => null
    };
}
