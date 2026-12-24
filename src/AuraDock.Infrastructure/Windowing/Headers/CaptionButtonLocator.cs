using AuraDock.Domain.Windowing;
using AuraDock.Domain.Windowing.Headers;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.UseCases.Windowing.Headers;

namespace AuraDock.Infrastructure.Windowing.Headers;

// Asks the app itself where its buttons are, the same question Windows makes to show the snap layouts.
internal sealed class CaptionButtonLocator
{
    private const uint HitTestMessage = 0x0084;
    private const uint SkipInvisible = 0x0001;
    private const uint AbortIfHung = 0x0002;
    private const uint TimeoutMs = 40;
    private const int MinimizeHit = 8;
    private const int MaximizeHit = 9;
    private const int CloseHit = 20;
    private const int MaximumChildDepth = 3;

    private readonly CaptionButtonMemory memory = new(TimeProvider.System);

    public CaptionButtons? Locate(nint window, ScreenRect visible, bool isMaximized)
    {
        var bounds = WindowInspector.GetBounds(window);
        var scan = new CaptionButtonScan(visible, (x, y) => HitTest(window, x, y));
        return memory.Find(window, isMaximized, scan, () => WindowInspector.GetBounds(window) != bounds);
    }

    public void Forget(Predicate<nint> isGone) => memory.Forget(isGone);

    // Some apps answer from an invisible child that sits over their header.
    private static CaptionButton? HitTest(nint window, int x, int y)
    {
        var position = (nint)((y << 16) | (x & 0xFFFF));
        var current = window;
        for (var depth = 0; depth <= MaximumChildDepth; depth++)
        {
            if (User32.SendMessageTimeoutW(current, HitTestMessage, 0, position, AbortIfHung, TimeoutMs, out var answer) == 0) return null;
            if (ToButton((int)answer) is var button && button != CaptionButton.None) return button;

            var point = new NativePoint { X = x, Y = y };
            User32.ScreenToClient(current, ref point);
            var child = User32.ChildWindowFromPointEx(current, point, SkipInvisible);
            if (child == 0 || child == current) return CaptionButton.None;
            current = child;
        }
        return CaptionButton.None;
    }

    private static CaptionButton ToButton(int hit) => hit switch
    {
        MinimizeHit => CaptionButton.Minimize,
        MaximizeHit => CaptionButton.Maximize,
        CloseHit => CaptionButton.Close,
        _ => CaptionButton.None
    };
}
