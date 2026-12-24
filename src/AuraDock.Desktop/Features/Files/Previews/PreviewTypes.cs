using System.IO;

namespace AuraDock.Desktop.Features.Files.Previews;

internal static class PreviewTypes
{
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tif", ".tiff", ".ico", ".webp", ".heic" };

    public static bool IsImage(string path) => ImageExtensions.Contains(Path.GetExtension(path));
}
