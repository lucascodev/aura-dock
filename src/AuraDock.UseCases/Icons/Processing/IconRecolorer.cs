using AuraDock.Domain.Theming.Icons;
using AuraDock.UseCases.Icons.Analysis;

namespace AuraDock.UseCases.Icons.Processing;

public static class IconRecolorer
{
    private const double GlyphBaseLightness = 0.62;

    public static IconPixels Apply(IconPixels icon, IconStyle style, IconAnalysis analysis, RgbColor singleColor) => style switch
    {
        IconStyle.Vivid when !analysis.FillsSquare => Tint(icon, analysis.DominantColor, GlyphBaseLightness),
        IconStyle.SingleColor => Tint(icon, singleColor, analysis.FillsSquare ? 0 : GlyphBaseLightness),
        IconStyle.Gray => Tint(icon, RgbColor.Black, 0, false),
        _ => icon
    };

    private static IconPixels Tint(IconPixels icon, RgbColor dark, double baseLightness, bool normalize = true)
    {
        var source = icon.PremultipliedBgra;
        var (minimum, range) = normalize ? GetLuminanceRange(source) : (0, 255);
        var result = new byte[source.Length];

        for (var i = 0; i < source.Length; i += 4)
        {
            var alpha = source[i + 3] / 255.0;
            if (alpha == 0) continue;
            var relative = Math.Clamp((GetLuminance(source, i) - minimum) / range, 0, 1);
            var color = dark.MixWith(RgbColor.White, baseLightness + ((1 - baseLightness) * relative));
            result[i] = (byte)(color.Blue * alpha);
            result[i + 1] = (byte)(color.Green * alpha);
            result[i + 2] = (byte)(color.Red * alpha);
            result[i + 3] = source[i + 3];
        }
        return icon with { PremultipliedBgra = result };
    }

    private static (double Minimum, double Range) GetLuminanceRange(byte[] pixels)
    {
        var minimum = 255.0;
        var maximum = 0.0;
        for (var i = 0; i < pixels.Length; i += 4)
        {
            if (pixels[i + 3] < 200) continue;
            var luminance = GetLuminance(pixels, i);
            minimum = Math.Min(minimum, luminance);
            maximum = Math.Max(maximum, luminance);
        }
        // A flat icon has no contrast to stretch, so it is drawn fully light.
        return maximum - minimum < 12 ? (minimum - 255, 255) : (minimum, maximum - minimum);
    }

    private static double GetLuminance(byte[] pixels, int index)
    {
        var alpha = Math.Max(1, (int)pixels[index + 3]) / 255.0;
        return ((0.114 * pixels[index]) + (0.587 * pixels[index + 1]) + (0.299 * pixels[index + 2])) / alpha;
    }
}
