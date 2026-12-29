using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;

namespace AuraDock.Infrastructure.Windowing.Surfaces;

internal static class OverlayWindow
{
    private const nint TopmostOrder = -1;
    private const nint TopOrder = 0;
    private const nint NotTopmostOrder = -2;
    private const nint BottomOrder = 1;
    private const uint PreviousRelation = 3;
    private const uint NoOrderChange = 0x0004;
    private const uint NoOwnerOrder = 0x0200;
    private const uint NoSize = 0x0001;
    private const uint NoMove = 0x0002;
    private const uint NoActivate = 0x0010;
    private const uint EnableFlag = 0x1;
    private const uint RegionFlag = 0x2;
    private const double PlaceTolerance = 1;

    public static void DisableActivation(nint window)
    {
        var style = User32.GetWindowLongW(window, User32.ExtendedStyleIndex);
        User32.SetWindowLongW(window, User32.ExtendedStyleIndex, style | User32.ToolWindowStyle | User32.NoActivateStyle);
    }

    public static void MoveTo(nint window, int left, int top) =>
        User32.SetWindowPos(window, TopmostOrder, left, top, 0, 0, NoSize | NoActivate);

    public static void Place(nint window, ScreenRect bounds)
    {
        if (User32.GetWindowRect(window, out var current) && IsAt(current, bounds)) return;
        // The edges are rounded, and not the size, so that the window ends at the edge of the screen.
        var (left, top) = ((int)Math.Round(bounds.Left), (int)Math.Round(bounds.Top));
        User32.SetWindowPos(window, 0, left, top, (int)Math.Round(bounds.Right) - left, (int)Math.Round(bounds.Bottom) - top, NoActivate | NoOwnerOrder | NoOrderChange);
    }

    // Keeps the overlay right above its target, and below everything that covers the target.
    public static void PlaceOver(nint overlay, nint target, ScreenRect bounds, bool isActive)
    {
        // Every click on an app raises it over a window that is only right above it, and no event tells about it.
        // While the app is the active one, its overlay stays in the layer that no click can cover.
        if (isActive && !IsTopmost(target))
        {
            KeepInFront(overlay, target);
            User32.SetWindowPos(overlay, 0, (int)bounds.Left, (int)bounds.Top, (int)bounds.Width, (int)bounds.Height, NoActivate | NoOwnerOrder | NoOrderChange);
            return;
        }
        var above = User32.GetWindow(target, PreviousRelation);
        var flags = NoActivate | NoOwnerOrder | (above == overlay && IsTopmost(overlay) == IsTopmost(target) ? NoOrderChange : 0);
        User32.SetWindowPos(overlay, GetOrder(overlay, target, above), (int)bounds.Left, (int)bounds.Top, (int)bounds.Width, (int)bounds.Height, flags);
    }

    // Goes to the back of the top layer, under the bars, menus and panels that are already there.
    public static void KeepInFront(nint overlay, nint target)
    {
        if (IsTopmost(overlay)) return;
        nint lowest = 0;
        for (var window = User32.GetWindow(target, PreviousRelation); window != 0 && lowest == 0; window = User32.GetWindow(window, PreviousRelation))
        {
            if (window != overlay && IsTopmost(window)) lowest = window;
        }
        RaiseToTop(overlay);
        if (lowest != 0) User32.SetWindowPos(overlay, lowest, 0, 0, 0, 0, NoSize | NoMove | NoActivate | NoOwnerOrder);
    }

    public static void PlaceUnder(nint window, nint other, ScreenRect bounds) =>
        User32.SetWindowPos(window, other == 0 ? TopmostOrder : other, (int)bounds.Left, (int)bounds.Top, (int)bounds.Width, (int)bounds.Height, NoActivate | NoOwnerOrder);

    public static void RaiseToTop(nint window) =>
        User32.SetWindowPos(window, TopmostOrder, 0, 0, 0, 0, NoSize | NoMove | NoActivate | NoOwnerOrder);

    public static void SendToBack(nint window) =>
        User32.SetWindowPos(window, BottomOrder, 0, 0, 0, 0, NoSize | NoMove | NoActivate | NoOwnerOrder);

    // The active window keeps its place in front of the one that is released.
    public static bool LeaveTop(nint window)
    {
        var active = User32.GetForegroundWindow();
        var order = active != 0 && active != window && !IsTopmost(active) ? active : NotTopmostOrder;
        User32.SetWindowPos(window, order, 0, 0, 0, 0, NoSize | NoMove | NoActivate | NoOwnerOrder);
        return !IsTopmost(window);
    }

    public static void OrderAbove(nint overlay, nint target)
    {
        if (TryGetOrderAbove(overlay, target, out var order)) User32.SetWindowPos(overlay, order, 0, 0, 0, 0, NoSize | NoMove | NoActivate | NoOwnerOrder);
    }

    // Returns false when the overlay is already in place.
    public static bool TryGetOrderAbove(nint overlay, nint target, out nint order)
    {
        var above = User32.GetWindow(target, PreviousRelation);
        order = GetOrder(overlay, target, above);
        return above != overlay;
    }

    // Win+D can lift the desktop, and what follows it, above windows that are always on top.
    public static void KeepAbove(nint window, nint other)
    {
        if (IsAbove(other, window)) RaiseToTop(window);
    }

    // Windows are listed from front to back.
    private static bool IsAbove(nint first, nint second)
    {
        nint found = 0;
        User32.EnumWindows((window, _) =>
        {
            if (window != first && window != second) return true;
            found = window;
            return false;
        }, 0);
        return found == first;
    }

    public static void HideFromSwitcher(nint window)
    {
        var style = User32.GetWindowLongW(window, User32.ExtendedStyleIndex);
        User32.SetWindowLongW(window, User32.ExtendedStyleIndex, style | User32.ToolWindowStyle);
    }

    // WPF rounds in its own way, and one pixel is not worth moving the window every second.
    private static bool IsAt(NativeRect current, ScreenRect bounds) =>
        Math.Abs(current.Left - bounds.Left) <= PlaceTolerance && Math.Abs(current.Top - bounds.Top) <= PlaceTolerance
        && Math.Abs(current.Right - bounds.Right) <= PlaceTolerance && Math.Abs(current.Bottom - bounds.Bottom) <= PlaceTolerance;

    private static nint GetOrder(nint overlay, nint target, nint above)
    {
        if (IsTopmost(target)) return above == 0 ? TopmostOrder : above;
        if (above != 0 && !IsTopmost(above)) return above;
        return IsTopmost(overlay) ? NotTopmostOrder : TopOrder;
    }

    public static bool IsTopmost(nint window) => (User32.GetWindowLongW(window, User32.ExtendedStyleIndex) & User32.TopmostStyle) != 0;

    // Blurring an empty region makes the window honor per-pixel transparency without being layered,
    // which live thumbnails require.
    public static void MakeTransparent(nint window)
    {
        var region = Gdi32.CreateRectRgn(0, 0, -1, -1);
        var blur = new BlurBehind { Flags = EnableFlag | RegionFlag, IsEnabled = 1, Region = region };
        Dwmapi.DwmEnableBlurBehindWindow(window, ref blur);
        Gdi32.DeleteObject(region);
    }
}
