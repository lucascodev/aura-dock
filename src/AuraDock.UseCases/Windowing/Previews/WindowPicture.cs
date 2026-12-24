namespace AuraDock.UseCases.Windowing.Previews;

// Premultiplied BGRA pixels of a window, with a transparent margin that lets its edges be drawn smoothly.
public sealed class WindowPicture
{
    public const int Margin = 2;
    private const uint Opaque = 0xFF000000;

    private readonly int contentWidth;
    private readonly int contentHeight;

    private WindowPicture(int contentWidth, int contentHeight)
    {
        this.contentWidth = contentWidth;
        this.contentHeight = contentHeight;
        Width = contentWidth + (2 * Margin);
        Height = contentHeight + (2 * Margin);
        Pixels = new uint[Width * Height];
    }

    public int Width { get; }
    public int Height { get; }
    public uint[] Pixels { get; }

    // What comes from the screen has no transparency information.
    public static WindowPicture FromScreen(ReadOnlySpan<uint> pixels, int width, int height)
    {
        var picture = new WindowPicture(width, height);
        for (var y = 0; y < height; y++)
        {
            var row = picture.GetRow(y);
            pixels.Slice(y * width, width).CopyTo(row);
            for (var x = 0; x < width; x++) row[x] |= Opaque;
        }
        return picture;
    }

    public void Draw(PictureLayer layer)
    {
        for (var y = Math.Max(0, -layer.Top); y < layer.Height && y + layer.Top < contentHeight; y++)
        {
            var row = GetRow(y + layer.Top);
            for (var x = Math.Max(0, -layer.Left); x < layer.Width && x + layer.Left < contentWidth; x++)
            {
                ref var below = ref row[x + layer.Left];
                below = Blend(layer.Pixels[(y * layer.Width) + x], below);
            }
        }
    }

    public void RoundCorners(int radius)
    {
        for (var y = 0; y < radius && y < contentHeight; y++)
        {
            for (var x = 0; x < radius && x < contentWidth; x++)
            {
                var distance = Math.Sqrt(Math.Pow(radius - x - 0.5, 2) + Math.Pow(radius - y - 0.5, 2));
                var coverage = Math.Clamp(radius - distance + 0.5, 0, 1);
                if (coverage >= 1) continue;
                Fade(x, y, coverage);
                Fade(contentWidth - 1 - x, y, coverage);
                Fade(x, contentHeight - 1 - y, coverage);
                Fade(contentWidth - 1 - x, contentHeight - 1 - y, coverage);
            }
        }
    }

    // Averages the pixels of each block, so the small picture stays smooth.
    public (uint[] Pixels, int Width, int Height) Shrink(int maximumSide)
    {
        var scale = Math.Min(1, (double)maximumSide / Math.Max(contentWidth, contentHeight));
        var width = Math.Max(1, (int)Math.Round(contentWidth * scale));
        var height = Math.Max(1, (int)Math.Round(contentHeight * scale));
        var result = new uint[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++) result[(y * width) + x] = Average(x * contentWidth / width, y * contentHeight / height, (x + 1) * contentWidth / width, (y + 1) * contentHeight / height);
        }
        return (result, width, height);
    }

    private uint Average(int left, int top, int right, int bottom)
    {
        ulong even = 0;
        ulong odd = 0;
        // Two channels are summed at once, with 32 bits for each.
        for (var y = top; y < bottom; y++)
        {
            foreach (var pixel in GetRow(y)[left..right])
            {
                even += (pixel & 0xFF) | ((ulong)(pixel & 0xFF0000) << 16);
                odd += ((pixel >> 8) & 0xFF) | ((ulong)(pixel >> 24) << 32);
            }
        }
        var count = (uint)((right - left) * (bottom - top));
        return ((uint)even / count) | (((uint)odd / count) << 8) | (((uint)(even >> 32) / count) << 16) | (((uint)(odd >> 32) / count) << 24);
    }

    private Span<uint> GetRow(int y) => Pixels.AsSpan(((y + Margin) * Width) + Margin, contentWidth);

    private void Fade(int x, int y, double amount)
    {
        ref var pixel = ref GetRow(y)[x];
        pixel = Multiply(pixel, (uint)Math.Round(amount * 255));
    }

    private static uint Blend(uint above, uint below) => above >> 24 == 255 ? above : above + Multiply(below, 255 - (above >> 24));

    private static uint Multiply(uint pixel, uint amount)
    {
        uint result = 0;
        for (var shift = 0; shift < 32; shift += 8) result |= ((((pixel >> shift) & 0xFF) * amount) + 127) / 255 << shift;
        return result;
    }
}
