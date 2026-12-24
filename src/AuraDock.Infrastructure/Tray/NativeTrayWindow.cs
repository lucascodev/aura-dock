using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Tray;

internal static class NativeTrayWindow
{
    public const string ClassName = "Shell_TrayWnd";

    // Aura Dock has a window of the same class, which must never be taken for the taskbar of Windows.
    public static nint Find() => Find(isOwn: false);

    public static nint FindOwn() => Find(isOwn: true);

    private static nint Find(bool isOwn)
    {
        nint window = 0;
        while ((window = User32.FindWindowExW(0, window, ClassName, null)) != 0)
        {
            User32.GetWindowThreadProcessId(window, out var processId);
            if ((processId == Environment.ProcessId) == isOwn) return window;
        }
        return 0;
    }
}
