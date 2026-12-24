using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Shortcuts;

internal static class KeyboardShortcut
{
    private const byte WindowsKey = 0x5B;
    private const uint ExtendedKey = 1;
    private const uint KeyUp = 2;

    public static void PressWindowsKey() => PressWithWindows(null, 0);

    public static void PressWithWindows(char letter) => PressWithWindows((byte)letter, 0);

    public static void PressArrowWithWindows(byte arrow) => PressWithWindows(arrow, ExtendedKey);

    private static void PressWithWindows(byte? key, uint flags)
    {
        User32.keybd_event(WindowsKey, 0, 0, 0);
        if (key is { } code)
        {
            User32.keybd_event(code, 0, flags, 0);
            User32.keybd_event(code, 0, flags | KeyUp, 0);
        }
        User32.keybd_event(WindowsKey, 0, KeyUp, 0);
    }
}
