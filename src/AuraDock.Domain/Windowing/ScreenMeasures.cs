namespace AuraDock.Domain.Windowing;

// The main screen in pixels, as the system counts it. Our own windows are measured in units, which are pixels only at 100%.
public sealed record ScreenMeasures(ScreenRect Bounds, ScreenRect FreeArea, double Scale)
{
    public ScreenRect BoundsInUnits => ToUnits(Bounds);
    public ScreenRect FreeAreaInUnits => ToUnits(FreeArea);

    // The free area is left out, because the dock and the bar change it themselves.
    public bool IsSameScreen(ScreenMeasures other) => Bounds == other.Bounds && Scale == other.Scale;

    private ScreenRect ToUnits(ScreenRect pixels) => new(pixels.Left / Scale, pixels.Top / Scale, pixels.Width / Scale, pixels.Height / Scale);
}
