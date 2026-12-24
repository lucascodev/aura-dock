using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.Infrastructure.Windowing.Surfaces;
using AuraDock.UseCases.DesktopArea;

namespace AuraDock.Infrastructure.DesktopArea;

public sealed class NativeDesktop : INativeDesktop
{
    private const uint NoOrderChange = 0x0004;
    private const string IconView = "SHELLDLL_DefView";
    private const string IconList = "SysListView32";
    private static readonly string[] DesktopClasses = ["Progman", "WorkerW"];

    private bool hidIcons;

    // Repeated calls matter: Explorer creates the icons again when it restarts.
    public void HideIcons()
    {
        var icons = FindIcons();
        // Whoever already hides the icons in Windows must not get them back when Aura Dock closes.
        if (icons == 0 || !User32.IsWindowVisible(icons)) return;
        User32.ShowWindow(icons, User32.HideCommand);
        hidIcons = true;
    }

    public void ShowIcons()
    {
        if (!hidIcons) return;
        hidIcons = false;
        var icons = FindIcons();
        if (icons != 0) User32.ShowWindow(icons, User32.ShowCommand);
    }

    // Staying right above the desktop of Windows also covers Win+D, which lifts that desktop above every app.
    public void KeepBehindApps(nint window)
    {
        var desktop = FindTopmostDesktop();
        if (desktop != 0) OverlayWindow.OrderAbove(window, desktop);
    }

    public void ConstrainOrder(nint window, nint request)
    {
        var desktop = FindTopmostDesktop();
        if (desktop == 0) return;
        var position = Marshal.PtrToStructure<WindowPosition>(request);
        if (OverlayWindow.TryGetOrderAbove(window, desktop, out var order))
        {
            position.Order = order;
            position.Flags &= ~NoOrderChange;
        }
        else
        {
            position.Flags |= NoOrderChange;
        }
        Marshal.StructureToPtr(position, request, false);
    }

    private static nint FindIcons()
    {
        nint icons = 0;
        User32.EnumWindows((window, _) =>
        {
            if (!IsDesktop(window)) return true;
            var view = User32.FindWindowExW(window, 0, IconView, null);
            if (view != 0) icons = User32.FindWindowExW(view, 0, IconList, null);
            return icons == 0;
        }, 0);
        return icons;
    }

    // Windows are listed from front to back.
    private static nint FindTopmostDesktop()
    {
        nint desktop = 0;
        User32.EnumWindows((window, _) =>
        {
            if (!User32.IsWindowVisible(window) || !IsDesktop(window)) return true;
            desktop = window;
            return false;
        }, 0);
        return desktop;
    }

    private static bool IsDesktop(nint window)
    {
        var name = new StringBuilder(64);
        User32.GetClassNameW(window, name, name.Capacity);
        return DesktopClasses.Contains(name.ToString());
    }
}
