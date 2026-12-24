using System.Collections.Concurrent;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.Desktop.Common.Drawing;

// WPF skips pixels when it draws an image much smaller than it is, so versions close to each size are prepared here.
internal sealed class ScaledImage(BitmapSource original)
{
    private const int BytesPerPixel = 4;
    private static readonly int[] Sides = [16, 20, 24, 28, 32, 38, 44, 52, 62, 74, 88, 104, 124, 148, 176, 210];

    private readonly ConcurrentDictionary<int, BitmapSource> versions = new();

    public BitmapSource Original => original;

    private int LongestSide => Math.Max(original.PixelWidth, original.PixelHeight);

    public BitmapSource Get(double side)
    {
        var fitting = Sides.FirstOrDefault(candidate => candidate >= side - 0.5);
        return fitting == 0 || fitting >= LongestSide ? original : versions.GetOrAdd(fitting, Create);
    }

    private BitmapSource Create(int side)
    {
        var stride = original.PixelWidth * BytesPerPixel;
        var pixels = new byte[stride * original.PixelHeight];
        original.CopyPixels(pixels, stride, 0);
        var width = Math.Max(1, (int)Math.Round((double)original.PixelWidth * side / LongestSide));
        var height = Math.Max(1, (int)Math.Round((double)original.PixelHeight * side / LongestSide));
        var shrunk = AreaScaler.Shrink(pixels, original.PixelWidth, original.PixelHeight, width, height);
        var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, shrunk, width * BytesPerPixel);
        bitmap.Freeze();
        return bitmap;
    }
}
