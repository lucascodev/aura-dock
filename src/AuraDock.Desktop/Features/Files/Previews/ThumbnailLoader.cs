using System.IO;
using System.Windows.Media.Imaging;

namespace AuraDock.Desktop.Features.Files.Previews;

internal static class ThumbnailLoader
{
    public static Task<BitmapSource?> LoadAsync(string path, int width) => Task.Run(() =>
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var original = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None).PixelWidth;
            stream.Position = 0;
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            // A small picture would become larger and blurred.
            if (original > width) bitmap.DecodePixelWidth = width;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
            return (BitmapSource?)bitmap;
        }
        catch (Exception exception) when (exception is IOException or NotSupportedException or FormatException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            return null;
        }
    });
}
