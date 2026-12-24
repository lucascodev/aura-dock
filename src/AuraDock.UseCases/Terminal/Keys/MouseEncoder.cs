using AuraDock.Domain.Terminal.Screen;

namespace AuraDock.UseCases.Terminal.Keys;

public static class MouseEncoder
{
    private const int MotionFlag = 32;
    private const int LargestOldPosition = 222;

    // Buttons: 0 left, 1 middle, 2 right, 3 none, 64 wheel up, 65 wheel down. Positions start at zero.
    public static string? Encode(TerminalModes modes, int button, int column, int row, bool isPress, bool isMotion, KeyModifiers modifiers)
    {
        var isWanted = modes.Mouse switch
        {
            MouseReporting.None => false,
            MouseReporting.Clicks => !isMotion,
            MouseReporting.Drags => !isMotion || button != 3,
            _ => true
        };
        if (!isWanted) return null;

        var code = button + (isMotion ? MotionFlag : 0) + (modifiers.HasFlag(KeyModifiers.Shift) ? 4 : 0) + (modifiers.HasFlag(KeyModifiers.Alt) ? 8 : 0) + (modifiers.HasFlag(KeyModifiers.Control) ? 16 : 0);
        if (modes.UsesSgrMouse) return $"\x1b[<{code};{column + 1};{row + 1}{(isPress ? 'M' : 'm')}";
        if (column > LargestOldPosition || row > LargestOldPosition) return null;
        if (!isPress) code = (code & ~3) | 3;
        return $"\x1b[M{(char)(32 + code)}{(char)(33 + column)}{(char)(33 + row)}";
    }
}
