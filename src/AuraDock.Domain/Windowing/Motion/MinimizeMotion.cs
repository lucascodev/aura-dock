using AuraDock.Domain.Common;

namespace AuraDock.Domain.Windowing.Motion;

public static class MinimizeMotion
{
    private const int GenieSegments = 72;
    private const double FunnelEnd = 0.45;
    private const double SlideStart = 0.18;
    private const double FadeStart = 0.84;

    // Neighbour rows share their points, so the sides are continuous lines instead of steps.
    public static IReadOnlyList<GenieRow> GetGenieRows(ScreenRect window, ScreenRect target, double progress)
    {
        var funnel = Ease(Math.Clamp(progress / FunnelEnd, 0, 1));
        var slide = Math.Clamp((progress - SlideStart) / (1 - SlideStart), 0, 1);
        slide *= slide;

        var rows = new GenieRow[GenieSegments + 1];
        for (var i = 0; i <= GenieSegments; i++)
        {
            var source = i / (double)GenieSegments;
            var y = Interpolation.Mix(window.Top + (source * window.Height), target.Top + (source * target.Height), slide);
            var narrowing = funnel * Ease(Math.Clamp((y - window.Top) / (target.Top - window.Top), 0, 1));
            rows[i] = new GenieRow(source, Interpolation.Mix(window.Left, target.Left, narrowing), Interpolation.Mix(window.Right, target.Right, narrowing), y);
        }
        return rows;
    }

    public static ScreenRect GetScaledWindow(ScreenRect window, ScreenRect target, double progress)
    {
        var amount = Ease(progress);
        return new ScreenRect(
            Interpolation.Mix(window.Left, target.Left, amount),
            Interpolation.Mix(window.Top, target.Top, amount),
            Interpolation.Mix(window.Width, target.Width, amount),
            Interpolation.Mix(window.Height, target.Height, amount));
    }

    public static IReadOnlyList<GenieRow> GetScaledRows(ScreenRect window, ScreenRect target, double progress)
    {
        var current = GetScaledWindow(window, target, progress);
        return [new GenieRow(0, current.Left, current.Right, current.Top), new GenieRow(1, current.Left, current.Right, current.Bottom)];
    }

    // The window lands whole on the icon, and only then fades over it.
    public static double GetTravel(double progress) => Math.Min(1, progress / FadeStart);

    public static double GetOpacity(double progress) =>
        progress <= FadeStart ? 1 : 1 - Math.Clamp((progress - FadeStart) / (1 - FadeStart), 0, 1);

    // Keeps the window proportions when it reaches the icon.
    public static ScreenRect FitInside(ScreenRect icon, ScreenRect window)
    {
        var scale = Math.Min(icon.Width / window.Width, icon.Height / window.Height);
        var width = window.Width * scale;
        var height = window.Height * scale;
        return new ScreenRect(icon.CenterX - (width / 2), icon.CenterY - (height / 2), width, height);
    }

    private static double Ease(double value) => value * value * (3 - (2 * value));
}
