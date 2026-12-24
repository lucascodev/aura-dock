namespace AuraDock.UseCases.Shortcuts;

public static class KeyCombinationText
{
    private static readonly (HeldModifiers Modifier, string Name)[] Modifiers =
        [(HeldModifiers.Windows, "Win"), (HeldModifiers.Control, "Ctrl"), (HeldModifiers.Alt, "Alt"), (HeldModifiers.Shift, "Shift")];

    public static string Get(KeyCombination keys)
    {
        var held = Modifiers.Where(item => keys.Held.HasFlag(item.Modifier)).Select(item => item.Name);
        return string.Join("+", keys.Key == 0 ? held : held.Append(GetName(keys.Key)));
    }

    private static string GetName(int key) => key switch
    {
        KeyCode.Escape => "Esc",
        KeyCode.Space => T("Space", "key"),
        KeyCode.PageUp => "Page Up",
        KeyCode.PageDown => "Page Down",
        KeyCode.Up => "↑",
        KeyCode.F2 => "F2",
        _ => ((char)key).ToString()
    };
}
