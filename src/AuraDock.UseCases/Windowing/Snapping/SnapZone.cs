using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Snapping;

public static class SnapZone
{
    // Edges are rounded instead of sizes, so neighbours never overlap or leave a line between them.
    public static ScreenRect Place(ScreenRect zone, ScreenRect area, double gap)
    {
        var left = Math.Round(area.Left + (zone.Left * area.Width) + GetInset(zone.Left, 0, gap));
        var top = Math.Round(area.Top + (zone.Top * area.Height) + GetInset(zone.Top, 0, gap));
        var right = Math.Round(area.Left + (zone.Right * area.Width) - GetInset(zone.Right, 1, gap));
        var bottom = Math.Round(area.Top + (zone.Bottom * area.Height) - GetInset(zone.Bottom, 1, gap));
        return new ScreenRect(left, top, right - left, bottom - top);
    }

    public static bool IsWholeArea(ScreenRect zone) => IsSame(zone.Width, 1) && IsSame(zone.Height, 1);

    // Two neighbours share the gap between them.
    private static double GetInset(double edge, double screenEdge, double gap) => IsSame(edge, screenEdge) ? gap : gap / 2;

    private static bool IsSame(double first, double second) => Math.Abs(first - second) < 0.001;
}
