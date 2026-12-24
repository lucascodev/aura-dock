using System.Windows.Media;
using System.Windows.Media.Imaging;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Previews;

// Small pictures of the minimized windows, taken right before they leave the screen.
internal sealed class WindowPreviews
{
    private const int MaximumSide = 256;

    private readonly Dictionary<nint, ScaledImage> images = [];

    public event Action<nint>? Changed;

    public ScaledImage? Find(nint window) => images.GetValueOrDefault(window);

    public void Set(nint window, WindowPicture picture)
    {
        var (pixels, width, height) = picture.Shrink(MaximumSide);
        var image = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, pixels, width * 4);
        image.Freeze();
        images[window] = new ScaledImage(image);
        Changed?.Invoke(window);
    }

    public void Remove(nint window) => images.Remove(window);
}
