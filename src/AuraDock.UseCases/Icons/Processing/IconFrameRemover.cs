using AuraDock.Domain.Common;

namespace AuraDock.UseCases.Icons.Processing;

// The shell draws small icons centered inside a thin frame. This finds that frame and enlarges the icon instead.
public static class IconFrameRemover
{
    private const int FrameSearchDepth = 6;
    private const int VisibleAlpha = 40;
    private const double MinimumFrameCoverage = 0.9;
    private const double MaximumContentShare = 0.7;
    private const double OutputMargin = 0.08;

    public static IconPixels Apply(IconPixels icon)
    {
        var depth = FindFrameDepth(icon);
        if (depth < 0) return icon;

        var bounds = FindContent(icon, depth);
        if (bounds is not { } content || content.Side > icon.Size * MaximumContentShare) return icon;
        return Enlarge(icon, content);
    }

    private static int FindFrameDepth(IconPixels icon)
    {
        for (var depth = 0; depth < FrameSearchDepth; depth++)
        {
            if (GetRingCoverage(icon, depth) < MinimumFrameCoverage) continue;
            while (depth < FrameSearchDepth && GetRingCoverage(icon, depth) >= MinimumFrameCoverage) depth++;
            var clearRing = depth + 1;
            return depth < FrameSearchDepth && GetRingCoverage(icon, clearRing) < 0.05 ? clearRing : -1;
        }
        return -1;
    }

    private static double GetRingCoverage(IconPixels icon, int depth)
    {
        var last = icon.Size - 1 - depth;
        var visible = 0;
        var total = 0;
        for (var i = depth; i <= last; i++)
        {
            visible += (IsVisible(icon, i, depth) ? 1 : 0) + (IsVisible(icon, i, last) ? 1 : 0) + (IsVisible(icon, depth, i) ? 1 : 0) + (IsVisible(icon, last, i) ? 1 : 0);
            total += 4;
        }
        return total == 0 ? 0 : visible / (double)total;
    }

    private static (double CenterX, double CenterY, double Side)? FindContent(IconPixels icon, int inset)
    {
        int left = icon.Size, top = icon.Size, right = -1, bottom = -1;
        for (var y = inset; y < icon.Size - inset; y++)
        {
            for (var x = inset; x < icon.Size - inset; x++)
            {
                if (!IsVisible(icon, x, y)) continue;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
                top = Math.Min(top, y);
                bottom = Math.Max(bottom, y);
            }
        }
        if (right < 0) return null;
        return ((left + right + 1) / 2.0, (top + bottom + 1) / 2.0, Math.Max(right - left, bottom - top) + 1);
    }

    private static IconPixels Enlarge(IconPixels icon, (double CenterX, double CenterY, double Side) content)
    {
        var size = icon.Size;
        var scale = content.Side / (size * (1 - (2 * OutputMargin)));
        var result = new byte[size * size * 4];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var sourceX = content.CenterX + ((x + 0.5 - (size / 2.0)) * scale) - 0.5;
                var sourceY = content.CenterY + ((y + 0.5 - (size / 2.0)) * scale) - 0.5;
                var reach = (content.Side / 2) + 0.5;
                if (Math.Abs(sourceX + 0.5 - content.CenterX) > reach || Math.Abs(sourceY + 0.5 - content.CenterY) > reach) continue;
                Sample(icon, sourceX, sourceY, result, ((y * size) + x) * 4);
            }
        }
        return new IconPixels(size, result);
    }

    private static void Sample(IconPixels icon, double x, double y, byte[] target, int index)
    {
        var left = (int)Math.Floor(x);
        var top = (int)Math.Floor(y);
        var horizontal = x - left;
        var vertical = y - top;
        for (var channel = 0; channel < 4; channel++)
        {
            var upper = Interpolation.Mix(Read(icon, left, top, channel), Read(icon, left + 1, top, channel), horizontal);
            var lower = Interpolation.Mix(Read(icon, left, top + 1, channel), Read(icon, left + 1, top + 1, channel), horizontal);
            target[index + channel] = (byte)Math.Round(Interpolation.Mix(upper, lower, vertical));
        }
    }

    private static byte Read(IconPixels icon, int x, int y, int channel) =>
        x < 0 || y < 0 || x >= icon.Size || y >= icon.Size ? (byte)0 : icon.PremultipliedBgra[(((y * icon.Size) + x) * 4) + channel];

    private static bool IsVisible(IconPixels icon, int x, int y) => Read(icon, x, y, 3) >= VisibleAlpha;
}
