using System.IO;
using AuraDock.Domain.Files;

namespace AuraDock.Desktop.Features.Files.Previews;

internal static class PreviewTypes
{
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tif", ".tiff", ".ico", ".webp", ".heic" };

    private const long MaximumBytes = 60 * 1024 * 1024;

    // Opening a file that is only online would download it.
    public static bool CanRead(FileItem item) => item is { IsFolder: false, IsOnlineOnly: false, Size: > 0 and <= MaximumBytes };

    public static bool IsImage(string path) => ImageExtensions.Contains(Path.GetExtension(path));
}
