using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Keys;

internal static class KeyboardHook
{
    public const int LowLevelKeyboard = 13;

    public delegate nint Procedure(int code, nint message, nint data);

    [DllImport("user32.dll", SetLastError = true)] public static extern nint SetWindowsHookExW(int kind, Procedure procedure, nint module, uint thread);
    [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(nint hook);
    [DllImport("user32.dll")] public static extern nint CallNextHookEx(nint hook, int code, nint message, nint data);
    [DllImport("user32.dll")] public static extern bool PostThreadMessageW(uint thread, uint message, nint first, nint second);
    [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
}
