using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AuraDock.Desktop.Common.Drawing;

// Swaps the images inside for the version that fits the size on screen, also while the dock magnifies.
internal class ScalingTile : Viewbox
{
    private readonly List<(ImageBrush Brush, ScaledImage Image, double Length)> brushes = [];
    private double outerScale = 1;

    // For tiles inside another one that is scaled too.
    public double OuterScale
    {
        get => outerScale;
        set
        {
            outerScale = value;
            UpdateImages(RenderSize);
        }
    }

    // The length is what the whole image would measure inside the canvas of the tile.
    public ImageBrush CreateBrush(ScaledImage image, double length)
    {
        var brush = new ImageBrush(image.Original);
        RenderOptions.SetBitmapScalingMode(brush, BitmapScalingMode.HighQuality);
        brushes.Add((brush, image, length));
        return brush;
    }

    public void ForgetBrushes() => brushes.Clear();

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateImages(sizeInfo.NewSize);
    }

    protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        UpdateImages(RenderSize);
    }

    private void UpdateImages(Size size)
    {
        if (Child is not FrameworkElement { Width: > 0 } canvas || size.Width <= 0) return;
        var scale = size.Width / canvas.Width * outerScale * VisualTreeHelper.GetDpi(this).DpiScaleX;
        foreach (var (brush, image, length) in brushes)
        {
            var version = image.Get(length * scale);
            if (!ReferenceEquals(brush.ImageSource, version)) brush.ImageSource = version;
        }
    }
}
