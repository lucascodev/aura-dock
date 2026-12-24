using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Icons.Analysis;

// Some apps deliver colors that were not multiplied by their transparency, and the smoothed border then shows as a light outline.
public static class IconAlpha
{
    // Old icons come with the transparency empty in every pixel.
    public static bool IsUsed(byte[] pixels)
    {
        for (var i = 3; i < pixels.Length; i += 4)
        {
            if (pixels[i] != 0) return true;
        }
        return false;
    }

    private const int Tolerance = 2;
    private const double StraightShare = 0.4;

    public static IconPixels Normalize(IconPixels icon)
    {
        var pixels = icon.PremultipliedBgra;
        var translucent = 0;
        var tooBright = 0;
        for (var i = 0; i < pixels.Length; i += 4)
        {
            if (pixels[i + 3] is 0 or 255) continue;
            translucent++;
            if (GetBrightest(pixels, i) > pixels[i + 3] + Tolerance) tooBright++;
        }
        if (tooBright == 0) return icon;

        // When most of the border is too bright the whole icon uses the other format. A few pixels alone are only rounding.
        var isStraight = tooBright >= translucent * StraightShare;
        var result = (byte[])pixels.Clone();
        for (var i = 0; i < result.Length; i += 4)
        {
            var alpha = result[i + 3];
            if (alpha == 255) continue;
            for (var channel = i; channel < i + 3; channel++)
            {
                result[channel] = isStraight ? (byte)(((result[channel] * alpha) + 127) / 255) : Math.Min(result[channel], alpha);
            }
        }
        return new IconPixels(icon.Size, result);
    }

    private static int GetBrightest(byte[] pixels, int index) => Math.Max(pixels[index], Math.Max(pixels[index + 1], pixels[index + 2]));
}
