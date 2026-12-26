using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

// The libarchive that comes with Windows 11, the same one that the Explorer uses for these formats.
internal static class ArchiveInt
{
    public const string Library = "archiveint.dll";

    public const int EndOfFile = 1;
    public const int Ok = 0;
    public const int Warning = -20;
    public const int HasEncryptedEntries = 1;

    public const int FileKind = 0x8000;
    public const int FolderKind = 0x4000;

    [DllImport(Library)] public static extern nint archive_liblzma_version();
    [DllImport(Library)] public static extern nint archive_read_new();
    [DllImport(Library)] public static extern int archive_read_free(nint archive);

    [DllImport(Library)] public static extern int archive_read_support_filter_gzip(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_filter_bzip2(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_filter_xz(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_filter_zstd(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_format_tar(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_format_7zip(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_format_rar(nint archive);
    [DllImport(Library)] public static extern int archive_read_support_format_rar5(nint archive);

    // The last name is null, to tell where they end.
    [DllImport(Library)]
    public static extern int archive_read_open_filenames_w(nint archive, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string?[] files, nuint blockSize);

    [DllImport(Library)] public static extern int archive_read_has_encrypted_entries(nint archive);
    [DllImport(Library)] public static extern int archive_read_next_header(nint archive, out nint entry);
    [DllImport(Library)] public static extern int archive_read_data_block(nint archive, out nint block, out nuint size, out long offset);

    [DllImport(Library)] public static extern nint archive_entry_pathname_w(nint entry);
    [DllImport(Library)] public static extern nint archive_entry_hardlink_w(nint entry);
    [DllImport(Library)] public static extern ushort archive_entry_filetype(nint entry);
    [DllImport(Library)] public static extern int archive_entry_is_encrypted(nint entry);
    [DllImport(Library)] public static extern int archive_entry_size_is_set(nint entry);
    [DllImport(Library)] public static extern long archive_entry_size(nint entry);
    [DllImport(Library)] public static extern int archive_entry_mtime_is_set(nint entry);
    [DllImport(Library)] public static extern long archive_entry_mtime(nint entry);
}
