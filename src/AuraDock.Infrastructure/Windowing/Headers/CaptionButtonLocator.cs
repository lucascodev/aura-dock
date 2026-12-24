using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;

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
    private const int ResizeBorder = 14;
    private const int Step = 2;
    private const int MaximumWidth = 400;
    private const int MaximumHeight = 80;
    private const int MaximumChildDepth = 3;
    private const int MaximumAttempts = 6;
    private const long RetryMs = 2000;

    private readonly Dictionary<(nint Window, bool IsMaximized), Search> searches = [];

    private sealed record Search(CaptionButtons? Result, int Attempts, long Time);

    public CaptionButtons? Locate(nint window, ScreenRect visible, bool isMaximized)
    {
        var key = (window, isMaximized);
        searches.TryGetValue(key, out var last);
        if (last?.Result is not null) return last.Result;
        // An app that is still opening may not answer yet.
        if (last is not null && (last.Attempts >= MaximumAttempts || Environment.TickCount64 - last.Time < RetryMs)) return null;

        var result = Measure(window, visible);
        searches[key] = new Search(result, (last?.Attempts ?? 0) + 1, Environment.TickCount64);
        return result;
    }

    public void Forget(Predicate<nint> isGone)
    {
        foreach (var key in searches.Keys.Where(key => isGone(key.Window)).ToList()) searches.Remove(key);
    }

    private static CaptionButtons? Measure(nint window, ScreenRect visible)
    {
        var right = (int)visible.Right - ResizeBorder;
        var top = (int)visible.Top + ResizeBorder;
        if (HitTest(window, right, top) != CloseHit) return null;

        var left = right;
        var foundMinimize = false;
        while (visible.Right - left < MaximumWidth && HitTest(window, left - Step, top) is var hit && hit is MinimizeHit or MaximizeHit or CloseHit)
        {
            foundMinimize |= hit == MinimizeHit;
            left -= Step;
        }
        if (!foundMinimize) return null;
        // The search advances two pixels at a time and can stop one short of the edge.
        if (HitTest(window, left - 1, top) == MinimizeHit) left--;

        var bottom = top;
        while (bottom - visible.Top < MaximumHeight && HitTest(window, right, bottom + 1) == CloseHit) bottom++;
        return new CaptionButtons((int)visible.Right - left, bottom + 1 - (int)visible.Top);
    }

    // Some apps answer from an invisible child that sits over their header.
    private static int HitTest(nint window, int x, int y)
    {
        var position = (nint)((y << 16) | (x & 0xFFFF));
        var current = window;
        for (var depth = 0; depth <= MaximumChildDepth; depth++)
        {
            if (User32.SendMessageTimeoutW(current, HitTestMessage, 0, position, AbortIfHung, TimeoutMs, out var answer) == 0) return 0;
            if ((int)answer is MinimizeHit or MaximizeHit or CloseHit) return (int)answer;

            var point = new NativePoint { X = x, Y = y };
            User32.ScreenToClient(current, ref point);
            var child = User32.ChildWindowFromPointEx(current, point, SkipInvisible);
            if (child == 0 || child == current) return 0;
            current = child;
        }
        return 0;
    }
}
