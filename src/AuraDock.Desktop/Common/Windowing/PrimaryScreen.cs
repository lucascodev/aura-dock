using System.Windows;
using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Common.Windowing;

// In the units of our windows. WPF has the same measures, but keeps the scale that the screen had when the app opened.
internal static class PrimaryScreen
{
    public static double Width => Measures.BoundsInUnits.Width;
    public static double Height => Measures.BoundsInUnits.Height;
    public static double Scale => Measures.Scale;

    public static Rect WorkArea
    {
        get
        {
            var area = Measures.FreeAreaInUnits;
            return new Rect(area.Left, area.Top, area.Width, area.Height);
        }
    }

    public static ScreenMeasures Measures => WindowPlatform.Screen.Measure();
}
