using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Placement;

// Where a window goes when it is under the dock.
public static class SideClearance
{
    private const double SmallestShare = 0.6;

    // The other edge stays in place, unless the window would become too narrow or cannot change its size.
    public static ScreenRect? FromLeft(ScreenRect window, double limit, bool canResize)
    {
        if (window.Left >= limit || window.Right <= limit) return null;
        var width = window.Right - limit;
        return canResize && width >= window.Width * SmallestShare ? window with { Left = limit, Width = width } : window with { Left = limit };
    }

    // A window that already leaves the screen was put there on purpose.
    public static ScreenRect? FromBottom(ScreenRect window, double limit, double screenHeight, bool canResize)
    {
        if (window.Bottom <= limit || window.Top >= limit || window.Bottom > screenHeight + 1) return null;
        var height = limit - window.Top;
        return canResize && height >= window.Height * SmallestShare ? window with { Height = height } : window with { Top = limit - window.Height };
    }

    public static ScreenRect? FromRight(ScreenRect window, double limit, bool canResize)
    {
        if (window.Right <= limit || window.Left >= limit) return null;
        var width = limit - window.Left;
        return canResize && width >= window.Width * SmallestShare ? window with { Width = width } : window with { Left = limit - window.Width };
    }
}
