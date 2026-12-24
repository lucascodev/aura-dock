using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Icons.Analysis;

public static class SilhouetteAnalyzer
{
    private const int VisibleAlpha = 60;
    private const int OpaqueAlpha = 200;
    private const int Directions = 72;
    private const double EdgeDepth = 0.05;
    private const double MinimumAspect = 0.92;
    private const double MinimumSquareSide = 0.5;
    // A full circle covers 78% of its square, and a square with the usual rounded corners covers 95%.
    private const double SquareCoverage = 0.91;
    private const double RoundCoverage = 0.74;
    private const double MaximumColorSpread = 26;

    public static (IconSilhouette Silhouette, IconBounds Content, RgbColor EdgeColor) Analyze(IconPixels icon)
    {
        if (FindBounds(icon) is not { } area) return (IconSilhouette.Glyph, new IconBounds(0, 0, 1, 1), RgbColor.White);
        var content = new IconBounds((double)area.Left / icon.Size, (double)area.Top / icon.Size, (double)area.Width / icon.Size, (double)area.Height / icon.Size);
        var (edge, spread) = ReadEdge(icon, area);
        return (Classify(icon, area, content, spread), content, edge);
    }

    private static IconSilhouette Classify(IconPixels icon, Area area, IconBounds content, double spread)
    {
        if (content.Aspect < MinimumAspect) return IconSilhouette.Glyph;
        var coverage = GetCoverage(icon, area);
        if (coverage >= SquareCoverage && content.Side >= MinimumSquareSide) return IconSilhouette.Square;
        if (coverage is < RoundCoverage or >= SquareCoverage) return IconSilhouette.Glyph;
        return spread <= MaximumColorSpread ? IconSilhouette.Plate : IconSilhouette.Round;
    }

    private static Area? FindBounds(IconPixels icon)
    {
        int left = icon.Size, top = icon.Size, right = -1, bottom = -1;
        for (var y = 0; y < icon.Size; y++)
        {
            for (var x = 0; x < icon.Size; x++)
            {
                if (GetAlpha(icon, x, y) < VisibleAlpha) continue;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
                top = Math.Min(top, y);
                bottom = Math.Max(bottom, y);
            }
        }
        return right < 0 ? null : new Area(left, top, right - left + 1, bottom - top + 1);
    }

    private static double GetCoverage(IconPixels icon, Area area)
    {
        var opaque = 0;
        for (var y = area.Top; y < area.Top + area.Height; y++)
        {
            for (var x = area.Left; x < area.Left + area.Width; x++)
            {
                if (GetAlpha(icon, x, y) >= OpaqueAlpha) opaque++;
            }
        }
        return (double)opaque / (area.Width * area.Height);
    }

    // Walks inward from the outside in every direction and reads the color just past the smoothed border.
    private static (RgbColor Color, double Spread) ReadEdge(IconPixels icon, Area area)
    {
        var centerX = area.Left + (area.Width / 2.0);
        var centerY = area.Top + (area.Height / 2.0);
        var depth = Math.Max(1, EdgeDepth * Math.Max(area.Width, area.Height));
        var colors = new List<RgbColor>();
        for (var step = 0; step < Directions; step++)
        {
            var (sine, cosine) = Math.SinCos(2 * Math.PI * step / Directions);
            for (var distance = icon.Size * 0.75; distance > depth; distance--)
            {
                if (GetAlpha(icon, (int)(centerX + (cosine * distance)), (int)(centerY + (sine * distance))) < OpaqueAlpha) continue;
                var inner = distance - depth;
                colors.Add(GetColor(icon, (int)(centerX + (cosine * inner)), (int)(centerY + (sine * inner))));
                break;
            }
        }
        if (colors.Count == 0) return (RgbColor.White, double.MaxValue);

        var mean = new RgbColor(colors.Average(color => color.Red), colors.Average(color => color.Green), colors.Average(color => color.Blue));
        return (mean, colors.Average(color => GetDistance(color, mean)));
    }

    private static double GetDistance(RgbColor first, RgbColor second) =>
        Math.Sqrt(Math.Pow(first.Red - second.Red, 2) + Math.Pow(first.Green - second.Green, 2) + Math.Pow(first.Blue - second.Blue, 2));

    private static int GetAlpha(IconPixels icon, int x, int y) =>
        x < 0 || y < 0 || x >= icon.Size || y >= icon.Size ? 0 : icon.PremultipliedBgra[(((y * icon.Size) + x) * 4) + 3];

    private static RgbColor GetColor(IconPixels icon, int x, int y)
    {
        var index = ((Math.Clamp(y, 0, icon.Size - 1) * icon.Size) + Math.Clamp(x, 0, icon.Size - 1)) * 4;
        var pixels = icon.PremultipliedBgra;
        return new RgbColor(pixels[index + 2], pixels[index + 1], pixels[index]);
    }

    private readonly record struct Area(int Left, int Top, int Width, int Height);
}
