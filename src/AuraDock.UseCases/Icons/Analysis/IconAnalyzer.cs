using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Icons.Analysis;

public static class IconAnalyzer
{
    private const int HueBuckets = 12;
    private const int OpaqueAlpha = 200;
    private const double MinimumColorfulness = 0.06;
    private const double MaximumTileLuminance = 150;
    private static readonly RgbColor Neutral = new(74, 74, 82);

    public static IconAnalysis Analyze(IconPixels icon)
    {
        var (silhouette, content, edgeColor) = SilhouetteAnalyzer.Analyze(icon);
        return new IconAnalysis(silhouette, content, edgeColor, GetDominantColor(icon));
    }

    private static RgbColor GetDominantColor(IconPixels icon)
    {
        var pixels = icon.PremultipliedBgra;
        var weights = new double[HueBuckets];
        var sums = new RgbColor[HueBuckets];
        var visible = 0;

        for (var i = 0; i < pixels.Length; i += 4)
        {
            if (pixels[i + 3] < OpaqueAlpha) continue;
            visible++;
            var color = new RgbColor(pixels[i + 2], pixels[i + 1], pixels[i]);
            var maximum = Math.Max(color.Red, Math.Max(color.Green, color.Blue));
            var chroma = maximum - Math.Min(color.Red, Math.Min(color.Green, color.Blue));
            if (chroma < 1) continue;

            var weight = chroma / 255;
            var bucket = GetHueBucket(color, maximum, chroma);
            weights[bucket] += weight;
            sums[bucket] = new RgbColor(
                sums[bucket].Red + (color.Red * weight),
                sums[bucket].Green + (color.Green * weight),
                sums[bucket].Blue + (color.Blue * weight));
        }

        if (visible == 0 || weights.Sum() / visible < MinimumColorfulness) return Neutral;
        var best = Array.IndexOf(weights, weights.Max());
        var dominant = new RgbColor(sums[best].Red / weights[best], sums[best].Green / weights[best], sums[best].Blue / weights[best]);
        return Darken(dominant);
    }

    private static int GetHueBucket(RgbColor color, double maximum, double chroma)
    {
        double hue;
        if (maximum == color.Red) hue = ((color.Green - color.Blue) / chroma) + 6;
        else if (maximum == color.Green) hue = ((color.Blue - color.Red) / chroma) + 2;
        else hue = ((color.Red - color.Green) / chroma) + 4;
        return (int)Math.Round(hue * HueBuckets / 6) % HueBuckets;
    }

    private static RgbColor Darken(RgbColor color)
    {
        var excess = color.Luminance / MaximumTileLuminance;
        return excess <= 1 ? color : color.MixWith(RgbColor.Black, 1 - (1 / excess));
    }
}
