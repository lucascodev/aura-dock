using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AuraDock.Desktop.Features.Files.Selection;

// A picture that was copied and is not in any file, such as a screenshot.
internal static class ClipboardImage
{
    private const string PngFormat = "PNG";

    // Some programs, such as the ones of spreadsheets, add a picture to every text that is copied.
    public static bool IsAvailable => (Clipboard.ContainsImage() || Clipboard.ContainsData(PngFormat)) && !Clipboard.ContainsText();

    // Nothing when another program changed the clipboard in the meantime.
    public static async Task<byte[]?> ReadPngAsync()
    {
        // Browsers and screenshots already bring the file, with the transparent parts.
        if (Clipboard.GetData(PngFormat) is MemoryStream { Length: > 0 } png) return png.ToArray();
        if (Clipboard.GetImage() is not { } image) return null;
        // The other format has no reliable transparency, and the whole picture could disappear.
        var opaque = new FormatConvertedBitmap(image, PixelFormats.Bgr32, null, 0);
        opaque.Freeze();
        return await Task.Run(() => Encode(opaque));
    }

    private static byte[] Encode(BitmapSource image)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }
}
