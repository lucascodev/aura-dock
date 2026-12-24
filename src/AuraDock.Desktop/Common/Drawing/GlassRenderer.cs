using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Common.Drawing;

internal sealed class GlassRenderer(IWallpaperSource wallpaper)
{
    private const double Downscale = 4;
    private const int LuminanceSampleStep = 40;
    private const double LightThreshold = 165;

    private BitmapSource? image;
    private DateTime? imageVersion;

    public bool Refresh()
    {
        var version = wallpaper.GetVersion();
        if (version == imageVersion) return false;
        var loaded = Load();
        if (loaded is null) return false;
        image = loaded;
        imageVersion = version;
        return true;
    }

    public Brush? CreateBrush(Rect region, double blur)
    {
        var strip = Render(region, blur);
        if (strip is null) return null;
        // Unstretched and centered, the brush stays aligned with the wallpaper while the dock grows.
        var brush = new ImageBrush(strip) { Stretch = Stretch.None };
        brush.Freeze();
        return brush;
    }

    public bool IsLight(Rect region)
    {
        var strip = Render(region, 20);
        if (strip is null) return false;

        var stride = strip.PixelWidth * 4;
        var pixels = new byte[stride * strip.PixelHeight];
        strip.CopyPixels(pixels, stride, 0);

        var total = 0.0;
        var samples = 0;
        for (var i = 0; i < pixels.Length; i += LuminanceSampleStep)
        {
            total += (0.114 * pixels[i]) + (0.587 * pixels[i + 1]) + (0.299 * pixels[i + 2]);
            samples++;
        }
        return total / samples > LightThreshold;
    }

    private BitmapSource? Load()
    {
        try
        {
            using var stream = wallpaper.Open();
            if (stream is null) return null;
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.DecodePixelWidth = (int)(SystemParameters.PrimaryScreenWidth / 2);
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
        catch (Exception exception) when (exception is IOException or NotSupportedException or FormatException)
        {
            return null;
        }
    }

    private RenderTargetBitmap? Render(Rect region, double blur)
    {
        if (image is null) return null;

        var picture = new DrawingVisual();
        using (var context = picture.RenderOpen())
        {
            // The blur fades out at the image borders, so they are pushed off screen.
            var bounds = GetCoverBounds(image, region);
            bounds.Inflate(blur * 1.5, blur * 1.5);
            context.DrawImage(image, bounds);
        }
        if (blur > 0) picture.Effect = new BlurEffect { Radius = blur };

        // RenderTargetBitmap skips effects set directly on its root visual.
        var scene = new ContainerVisual();
        scene.Children.Add(picture);

        const double dpi = 96 / Downscale;
        var strip = new RenderTargetBitmap(
            Math.Max(1, (int)Math.Ceiling(region.Width / Downscale)),
            Math.Max(1, (int)Math.Ceiling(region.Height / Downscale)),
            dpi, dpi, PixelFormats.Pbgra32);
        strip.Render(scene);
        strip.Freeze();
        return strip;
    }

    private static Rect GetCoverBounds(BitmapSource source, Rect region)
    {
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        var screenHeight = SystemParameters.PrimaryScreenHeight;
        var scale = Math.Max(screenWidth / source.PixelWidth, screenHeight / source.PixelHeight);
        var width = source.PixelWidth * scale;
        var height = source.PixelHeight * scale;
        return new Rect(((screenWidth - width) / 2) - region.X, ((screenHeight - height) / 2) - region.Y, width, height);
    }
}
