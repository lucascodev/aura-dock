namespace AuraDock.Domain.Windowing.Headers;

public static class HeaderZones
{
    private const double EdgeThickness = 5;
    private const double CornerLength = 12;

    // The overlay hides the top resize border of the app, so it has to offer the same grip.
    public static HeaderZone Find(double x, double y, double width, bool canResize, HeaderCoverage coverage)
    {
        if (!canResize || y >= EdgeThickness) return HeaderZone.Caption;
        if (x > width - CornerLength) return HeaderZone.TopRight;
        return x < CornerLength && coverage == HeaderCoverage.Full ? HeaderZone.TopLeft : HeaderZone.Top;
    }
}
