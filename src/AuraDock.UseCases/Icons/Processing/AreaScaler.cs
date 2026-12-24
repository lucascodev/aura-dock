namespace AuraDock.UseCases.Icons.Processing;

// Each pixel of the result is the average of the area it covers, so thin lines and curves stay smooth.
public static class AreaScaler
{
    private const int Channels = 4;

    public static byte[] Shrink(byte[] pixels, int width, int height, int targetWidth, int targetHeight)
    {
        var columns = GetSpans(width, targetWidth);
        var rows = GetSpans(height, targetHeight);
        var narrow = new float[targetWidth * height * Channels];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < targetWidth; x++)
            {
                var output = ((y * targetWidth) + x) * Channels;
                foreach (var (source, weight) in columns[x])
                {
                    var input = ((y * width) + source) * Channels;
                    for (var channel = 0; channel < Channels; channel++) narrow[output + channel] += pixels[input + channel] * weight;
                }
            }
        }

        var result = new byte[targetWidth * targetHeight * Channels];
        var sums = new float[targetWidth * Channels];
        for (var y = 0; y < targetHeight; y++)
        {
            Array.Clear(sums);
            foreach (var (source, weight) in rows[y])
            {
                var input = source * sums.Length;
                for (var i = 0; i < sums.Length; i++) sums[i] += narrow[input + i] * weight;
            }
            for (var i = 0; i < sums.Length; i++) result[(y * sums.Length) + i] = (byte)Math.Clamp(sums[i] + 0.5f, 0, 255);
        }
        return result;
    }

    private static (int Source, float Weight)[][] GetSpans(int length, int targetLength)
    {
        var ratio = (double)length / targetLength;
        return Enumerable.Range(0, targetLength).Select(index =>
        {
            var start = index * ratio;
            var end = Math.Min(length, start + ratio);
            return Enumerable.Range((int)start, Math.Max(1, (int)Math.Ceiling(end) - (int)start))
                .Where(source => source < length)
                .Select(source => (source, (float)((Math.Min(end, source + 1) - Math.Max(start, source)) / (end - start))))
                .ToArray();
        }).ToArray();
    }
}
