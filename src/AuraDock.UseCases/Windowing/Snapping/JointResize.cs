using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.UseCases.Windowing.Snapping;

// While one window is resized, the ones that share the edge follow it.
public sealed class JointResize(GetOverviewWindows getWindows, IWindowPlacement placement)
{
    private readonly Dictionary<EdgeSide, (SharedEdge? Edge, double Distance)> edges = [];
    private IReadOnlyList<WindowTile> tiles = [];
    private ScreenRect initial;
    private nint resized;
    private double gap;

    public void Begin(nint window, double gapLength)
    {
        edges.Clear();
        resized = 0;
        // Windows takes care of the ones it placed itself.
        if (placement.IsMaximized(window) || placement.IsArranged(window)) return;
        resized = window;
        gap = gapLength;
        initial = placement.GetBounds(window);
        tiles = getWindows.Execute().Where(item => !item.IsMaximized && !item.IsFullscreen).Select(item => new WindowTile(item.Handle, item.Bounds)).ToList();
    }

    public void Follow()
    {
        if (resized == 0) return;
        var current = placement.GetBounds(resized);
        foreach (var (side, distance) in GetMoves(current))
        {
            var known = edges.TryGetValue(side, out var entry) ? entry : (SharedEdge.Find(tiles, resized, side, gap), 0);
            if (known.Item1 is { } edge && known.Item2 != distance)
            {
                foreach (var tile in edge.Move(distance).Where(tile => tile.Handle != resized)) placement.Place(tile.Handle, tile.Bounds);
            }
            edges[side] = (known.Item1, distance);
        }
    }

    // Called a moment after the end, when every app has already answered with the size it accepts.
    public void Settle()
    {
        foreach (var (edge, distance) in edges.Values)
        {
            if (edge is null || distance == 0) continue;
            var limited = edge.Limit(distance, placement.GetBounds);
            if (limited == distance) continue;
            foreach (var tile in edge.Move(limited)) placement.Place(tile.Handle, tile.Bounds);
        }
        edges.Clear();
        resized = 0;
    }

    // An edge that was moved before is included even when it came back, so the others come back too.
    private IEnumerable<(EdgeSide Side, double Distance)> GetMoves(ScreenRect current)
    {
        (EdgeSide Side, double Distance)[] all =
        [
            (EdgeSide.Left, current.Left - initial.Left),
            (EdgeSide.Right, current.Right - initial.Right),
            (EdgeSide.Top, current.Top - initial.Top),
            (EdgeSide.Bottom, current.Bottom - initial.Bottom)
        ];
        // Both sides together mean that the window moved.
        if ((all[0].Distance != 0 && all[1].Distance != 0) || (all[2].Distance != 0 && all[3].Distance != 0)) return [];
        return all.Where(move => move.Distance != 0 || edges.ContainsKey(move.Side)).ToList();
    }
}
