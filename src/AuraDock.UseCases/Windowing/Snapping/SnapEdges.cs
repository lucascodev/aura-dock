using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Snapping;

// The sides of the screen take half of it, the corners a quarter, and the top everything.
public static class SnapEdges
{
    private const double Reach = 6;
    private const double CornerReach = 0.18;

    public static ScreenRect? Find(double x, double y, ScreenRect area)
    {
        var isLeft = x <= area.Left + Reach;
        var isRight = x >= area.Right - 1 - Reach;
        if (!isLeft && !isRight) return y <= area.Top - Reach ? new ScreenRect(0, 0, 1, 1) : null;

        var left = isLeft ? 0 : 0.5;
        var height = area.Height * CornerReach;
        if (y < area.Top + height) return new ScreenRect(left, 0, 0.5, 0.5);
        if (y > area.Bottom - height) return new ScreenRect(left, 0.5, 0.5, 0.5);
        return new ScreenRect(left, 0, 0.5, 1);
    }
}
