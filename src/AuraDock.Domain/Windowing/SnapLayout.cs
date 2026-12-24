namespace AuraDock.Domain.Windowing;

// Zones are fractions of the free area of the screen.
public sealed record SnapLayout(IReadOnlyList<ScreenRect> Zones)
{
    public static SnapLayout FromColumns(params double[] widths)
    {
        var zones = new List<ScreenRect>();
        var left = 0.0;
        foreach (var width in widths)
        {
            zones.Add(new ScreenRect(left, 0, width, 1));
            left += width;
        }
        return new SnapLayout(zones);
    }
}
