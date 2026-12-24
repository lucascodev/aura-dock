using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Keys;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Windowing.Catalog;

internal static class ForegroundWindow
{
    private const uint AnyProcess = 0xFFFFFFFF;

    // Windows only lets the program that received the last input bring a window forward.
    // The mouse may have moved over another app since the click, and an empty event makes this one the last again.
    public static void Activate(nint window)
    {
        ClaimLastInput();
        if (User32.IsIconic(window)) User32.ShowWindowAsync(window, User32.RestoreCommand);
        User32.SetForegroundWindow(window);
    }

    // The dock never takes the focus, so the apps it starts need this permission to open in front.
    public static void AllowOthers()
    {
        ClaimLastInput();
        User32.AllowSetForegroundWindow(AnyProcess);
    }

    private static void ClaimLastInput()
    {
        var nothing = new[] { new InputEvent() };
        User32.SendInput(1, nothing, Marshal.SizeOf<InputEvent>());
    }
}
