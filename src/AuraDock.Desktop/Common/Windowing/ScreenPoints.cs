using System.Windows;
using System.Windows.Media;

namespace AuraDock.Desktop.Common.Windowing;

internal static class ScreenPoints
{
    // WPF gives points of the screen in pixels, and places windows in units.
    public static Point ToScreenUnits(this Visual visual, Point point)
    {
        var pixels = visual.PointToScreen(point);
        return PresentationSource.FromVisual(visual)?.CompositionTarget?.TransformFromDevice.Transform(pixels) ?? pixels;
    }
}
