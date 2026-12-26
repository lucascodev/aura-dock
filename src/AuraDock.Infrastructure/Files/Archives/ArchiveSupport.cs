using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Files.Archives;

// The first versions of Windows 11 have the library without these formats, and a later one may not have it at all.
internal static class ArchiveSupport
{
    private static readonly string[] Needed = [nameof(ArchiveInt.archive_read_support_format_rar5), nameof(ArchiveInt.archive_read_support_filter_zstd), nameof(ArchiveInt.archive_liblzma_version)];

    private static readonly Lazy<bool> Found = new(Look);

    public static bool IsAvailable => Found.Value;

    // The .7z needs LZMA, and the library tells whether it was made with it.
    private static bool Look() =>
        NativeLibrary.TryLoad(ArchiveInt.Library, typeof(ArchiveSupport).Assembly, DllImportSearchPath.System32, out var library)
        && Needed.All(name => NativeLibrary.TryGetExport(library, name, out _))
        && ArchiveInt.archive_liblzma_version() != 0;
}
