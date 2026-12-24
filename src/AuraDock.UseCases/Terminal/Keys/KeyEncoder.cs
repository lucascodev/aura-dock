namespace AuraDock.UseCases.Terminal.Keys;

public static class KeyEncoder
{
    public static string Encode(TerminalKey key, KeyModifiers modifiers, bool usesApplicationCursorKeys)
    {
        var hasModifiers = modifiers != KeyModifiers.None;
        var code = 1 + (int)modifiers;
        return key switch
        {
            TerminalKey.Enter => modifiers.HasFlag(KeyModifiers.Alt) ? "\x1b\r" : "\r",
            TerminalKey.Tab => modifiers.HasFlag(KeyModifiers.Shift) ? "\x1b[Z" : "\t",
            TerminalKey.Escape => "\x1b",
            TerminalKey.Backspace => (modifiers.HasFlag(KeyModifiers.Alt) ? "\x1b" : "") + (modifiers.HasFlag(KeyModifiers.Control) ? "\b" : "\x7f"),
            TerminalKey.Up => Cursor('A'),
            TerminalKey.Down => Cursor('B'),
            TerminalKey.Right => Cursor('C'),
            TerminalKey.Left => Cursor('D'),
            TerminalKey.Home => Cursor('H'),
            TerminalKey.End => Cursor('F'),
            TerminalKey.Insert => Numbered(2),
            TerminalKey.Delete => Numbered(3),
            TerminalKey.PageUp => Numbered(5),
            TerminalKey.PageDown => Numbered(6),
            >= TerminalKey.F1 and <= TerminalKey.F4 => Function((char)('P' + (key - TerminalKey.F1))),
            TerminalKey.F5 => Numbered(15),
            >= TerminalKey.F6 and <= TerminalKey.F10 => Numbered(17 + (key - TerminalKey.F6)),
            _ => Numbered(23 + (key - TerminalKey.F11))
        };

        string Cursor(char final) => hasModifiers ? $"\x1b[1;{code}{final}" : usesApplicationCursorKeys ? $"\x1bO{final}" : $"\x1b[{final}";
        string Numbered(int number) => hasModifiers ? $"\x1b[{number};{code}~" : $"\x1b[{number}~";
        string Function(char final) => hasModifiers ? $"\x1b[1;{code}{final}" : $"\x1bO{final}";
    }

    // Ctrl with a letter sends the matching control character, such as 3 for Ctrl+C.
    public static string? EncodeControl(char character)
    {
        var upper = char.ToUpperInvariant(character);
        if (upper is >= '@' and <= '_') return ((char)(upper - '@')).ToString();
        return upper == ' ' ? "\0" : null;
    }
}
