using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Drawing;

namespace AuraDock.Desktop.Features.Windowing.Previews;

// A picture of the window with the icon of its app in the corner. The place stays empty until the picture is taken.
internal sealed class MinimizedWindowIcon : ScalingTile
{
    private const double CanvasSize = 100;
    private const double PreviewSize = 94;
    private const double BadgeSize = 40;

    private readonly Grid canvas = new() { Width = CanvasSize, Height = CanvasSize };
    private readonly FrameworkElement badge;

    public MinimizedWindowIcon(FrameworkElement badge, ScaledImage? preview)
    {
        this.badge = badge;
        badge.Width = BadgeSize;
        badge.Height = BadgeSize;
        badge.HorizontalAlignment = HorizontalAlignment.Right;
        badge.VerticalAlignment = VerticalAlignment.Bottom;
        Child = canvas;
        Show(preview);
    }

    public void Show(ScaledImage? preview)
    {
        canvas.Children.Clear();
        ForgetBrushes();
        if (preview is null) return;
        canvas.Children.Add(CreatePreview(preview));
        canvas.Children.Add(badge);
        UpdateScale();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateScale();
    }

    private void UpdateScale()
    {
        if (ActualWidth <= 0) return;
        OuterScale = 1;
        if (badge is ScalingTile tile) tile.OuterScale = ActualWidth / CanvasSize;
    }

    private Border CreatePreview(ScaledImage preview)
    {
        var image = preview.Original;
        var scale = PreviewSize / Math.Max(image.PixelWidth, image.PixelHeight);
        return new Border
        {
            Width = image.PixelWidth * scale,
            Height = image.PixelHeight * scale,
            CornerRadius = new CornerRadius(6),
            Background = CreateBrush(preview, PreviewSize),
            BorderBrush = ThemeColors.ToBrush("#FFFFFF", 0.35),
            BorderThickness = new Thickness(1)
        };
    }
}
