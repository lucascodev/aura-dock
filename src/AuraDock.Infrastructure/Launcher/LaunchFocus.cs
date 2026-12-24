using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Infrastructure.Launcher;

// Brings forward the window of an app that was just opened, including one that was hidden in the tray.
public sealed class LaunchFocus : ILaunchFocus
{
    private const long WaitMs = 12_000;

    private readonly HashSet<nint> known = [];
    private long deadline;
    private nint expectedForeground;

    public void Begin()
    {
        ForegroundWindow.AllowOthers();
        known.Clear();
        foreach (var window in GetAppWindows()) known.Add(window);
        expectedForeground = User32.GetForegroundWindow();
        deadline = Environment.TickCount64 + WaitMs;
    }

    public void Check()
    {
        if (Environment.TickCount64 > deadline) return;
        var opened = GetAppWindows().Where(window => !known.Contains(window)).ToList();
        var foreground = User32.GetForegroundWindow();
        foreach (var window in opened) known.Add(window);

        if (opened.Contains(foreground))
        {
            expectedForeground = foreground;
            return;
        }
        // When our own launcher closes, the focus goes back to the app that was behind it.
        if (foreground != 0 && WindowInspector.IsOwnWindow(expectedForeground)) expectedForeground = foreground;
        // Whoever moved on to another app meanwhile must not be interrupted.
        var hasMovedOn = foreground != expectedForeground && foreground != 0 && WindowInspector.IsAppWindow(foreground);
        if (hasMovedOn)
        {
            deadline = 0;
            return;
        }
        if (opened.Count == 0) return;
        ForegroundWindow.Activate(opened[0]);
        expectedForeground = opened[0];
    }

    private static List<nint> GetAppWindows()
    {
        var windows = new List<nint>();
        User32.EnumWindows((window, _) =>
        {
            if (WindowInspector.IsAppWindow(window) && !WindowInspector.IsOwnWindow(window)) windows.Add(window);
            return true;
        }, 0);
        return windows;
    }
}
