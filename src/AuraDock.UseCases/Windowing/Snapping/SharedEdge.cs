using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Overview;

namespace AuraDock.UseCases.Windowing.Snapping;

// The line between windows placed side by side. Moving it makes one side smaller and the other larger.
public sealed class SharedEdge
{
    private const double Tolerance = 4;
    private const double SmallestContact = 40;
    private const double CoveredShare = 0.5;

    private readonly bool isVertical;
    private readonly List<WindowTile> before;
    private readonly List<WindowTile> after;

    private SharedEdge(bool isVertical, List<WindowTile> before, List<WindowTile> after)
    {
        this.isVertical = isVertical;
        this.before = before;
        this.after = after;
    }

    // The windows come from front to back, and the ones hidden behind others stay as they are.
    public static SharedEdge? Find(IReadOnlyList<WindowTile> windows, nint resized, EdgeSide side, double gap)
    {
        var visible = windows.Where((window, index) => window.Handle == resized || !windows.Take(index).Any(front => Covers(front.Bounds, window.Bounds))).ToList();
        if (visible.Find(window => window.Handle == resized) is not { } start) return null;

        var isVertical = side is EdgeSide.Left or EdgeSide.Right;
        var startsBefore = side is EdgeSide.Right or EdgeSide.Bottom;
        var before = new List<WindowTile>();
        var after = new List<WindowTile>();
        (startsBefore ? before : after).Add(start);

        // A window may touch several on the other side, and each of those may touch others on this one.
        for (var hasGrown = true; hasGrown;)
        {
            var newAfter = visible.Where(window => !after.Contains(window) && before.Exists(other => Touch(other.Bounds, window.Bounds, isVertical, gap))).ToList();
            after.AddRange(newAfter);
            var newBefore = visible.Where(window => !before.Contains(window) && after.Exists(other => Touch(window.Bounds, other.Bounds, isVertical, gap))).ToList();
            before.AddRange(newBefore);
            hasGrown = newAfter.Count + newBefore.Count > 0;
        }
        return before.Count == 0 || after.Count == 0 ? null : new SharedEdge(isVertical, before, after);
    }

    public IReadOnlyList<WindowTile> Move(double distance) =>
    [
        .. before.Select(window => window with { Bounds = MoveEnd(window.Bounds, distance) }),
        .. after.Select(window => window with { Bounds = MoveStart(window.Bounds, distance) })
    ];

    // Some apps refuse to get smaller than they need. Returns how far the line can go so that they fit.
    public double Limit(double distance, Func<nint, ScreenRect> getBounds)
    {
        var limited = distance;
        foreach (var window in before)
        {
            var excess = GetLength(getBounds(window.Handle)) - (GetLength(window.Bounds) + distance);
            if (excess > Tolerance) limited = Math.Max(limited, distance + excess);
        }
        if (limited != distance) return limited;
        foreach (var window in after)
        {
            var excess = GetLength(getBounds(window.Handle)) - (GetLength(window.Bounds) - distance);
            if (excess > Tolerance) limited = Math.Min(limited, distance - excess);
        }
        return limited;
    }

    private double GetLength(ScreenRect bounds) => isVertical ? bounds.Width : bounds.Height;

    private ScreenRect MoveEnd(ScreenRect bounds, double distance) => isVertical
        ? bounds with { Width = Math.Max(1, bounds.Width + distance) }
        : bounds with { Height = Math.Max(1, bounds.Height + distance) };

    private ScreenRect MoveStart(ScreenRect bounds, double distance) => isVertical
        ? bounds with { Left = bounds.Left + distance, Width = Math.Max(1, bounds.Width - distance) }
        : bounds with { Top = bounds.Top + distance, Height = Math.Max(1, bounds.Height - distance) };

    private static bool Touch(ScreenRect first, ScreenRect second, bool isVertical, double gap)
    {
        var space = isVertical ? second.Left - first.Right : second.Top - first.Bottom;
        var contact = isVertical
            ? Math.Min(first.Bottom, second.Bottom) - Math.Max(first.Top, second.Top)
            : Math.Min(first.Right, second.Right) - Math.Max(first.Left, second.Left);
        return Math.Abs(space - gap) <= Tolerance && contact >= SmallestContact;
    }

    private static bool Covers(ScreenRect front, ScreenRect back)
    {
        var width = Math.Min(front.Right, back.Right) - Math.Max(front.Left, back.Left);
        var height = Math.Min(front.Bottom, back.Bottom) - Math.Max(front.Top, back.Top);
        return width > 0 && height > 0 && width * height > back.Width * back.Height * CoveredShare;
    }
}
