using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Files.Archives;

// Goes through the items of a compressed file, one after the other. InvalidDataException means that it is damaged.
internal sealed class ArchiveReader : IDisposable
{
    private const int BlockSize = 64 * 1024;

    private readonly byte[] buffer = new byte[BlockSize];
    private readonly nint archive = ArchiveInt.archive_read_new();
    private nint entry;

    private ArchiveReader()
    {
    }

    // There is no answer when the letters of the name could not be read, and skipping the item would lose it.
    public string Name => Marshal.PtrToStringUni(ArchiveInt.archive_entry_pathname_w(entry)) ?? throw new InvalidDataException();
    // Another item of the same file, with the same content.
    public string? SameAs => Marshal.PtrToStringUni(ArchiveInt.archive_entry_hardlink_w(entry));
    public bool IsFolder => ArchiveInt.archive_entry_filetype(entry) == ArchiveInt.FolderKind;
    public bool IsFile => ArchiveInt.archive_entry_filetype(entry) == ArchiveInt.FileKind;
    public DateTime? ModifiedAt => ArchiveInt.archive_entry_mtime_is_set(entry) != 0 ? ReadDate(ArchiveInt.archive_entry_mtime(entry)) : null;

    public static ArchiveReader Open(IReadOnlyList<string> parts)
    {
        var reader = new ArchiveReader();
        try
        {
            reader.Start(parts);
            return reader;
        }
        catch
        {
            reader.Dispose();
            throw;
        }
    }

    public bool MoveNext()
    {
        var result = ArchiveInt.archive_read_next_header(archive, out entry);
        if (result == ArchiveInt.EndOfFile) return false;
        Require(result, ArchiveInt.archive_read_has_encrypted_entries(archive) == ArchiveInt.HasEncryptedEntries);
        return true;
    }

    public void CopyTo(Stream file)
    {
        if (ArchiveInt.archive_entry_is_encrypted(entry) != 0) throw CreateLocked();
        var end = 0L;
        while (true)
        {
            var result = ArchiveInt.archive_read_data_block(archive, out var block, out var size, out var offset);
            if (result == ArchiveInt.EndOfFile) break;
            Require(result, false);
            file.Position = offset;
            Copy(block, (long)size, file);
            end = Math.Max(end, offset + (long)size);
        }
        // Without its last part, a divided file ends early and the library does not complain.
        if (ArchiveInt.archive_entry_size_is_set(entry) != 0 && end != ArchiveInt.archive_entry_size(entry)) throw new InvalidDataException();
    }

    public void Dispose() => _ = ArchiveInt.archive_read_free(archive);

    // Only the formats that the menu offers, because each one is more code reading what came from others.
    private void Start(IReadOnlyList<string> parts)
    {
        _ = ArchiveInt.archive_read_support_filter_gzip(archive);
        _ = ArchiveInt.archive_read_support_filter_bzip2(archive);
        _ = ArchiveInt.archive_read_support_filter_xz(archive);
        _ = ArchiveInt.archive_read_support_filter_zstd(archive);
        _ = ArchiveInt.archive_read_support_format_tar(archive);
        _ = ArchiveInt.archive_read_support_format_7zip(archive);
        _ = ArchiveInt.archive_read_support_format_rar(archive);
        _ = ArchiveInt.archive_read_support_format_rar5(archive);
        Require(ArchiveInt.archive_read_open_filenames_w(archive, [.. parts, null], BlockSize), false);
    }

    private void Copy(nint block, long size, Stream file)
    {
        for (var copied = 0L; copied < size;)
        {
            var count = (int)Math.Min(buffer.Length, size - copied);
            Marshal.Copy(block + (nint)copied, buffer, 0, count);
            file.Write(buffer, 0, count);
            copied += count;
        }
    }

    private static void Require(int result, bool isEncrypted)
    {
        if (result is ArchiveInt.Ok or ArchiveInt.Warning) return;
        throw isEncrypted ? CreateLocked() : new InvalidDataException();
    }

    private static IOException CreateLocked() => new(T("This file has a password, and Windows only extracts the ones without it. Use the program that created it."));

    // A damaged date is not a reason to lose the file.
    private static DateTime? ReadDate(long seconds) =>
        seconds > 0 && seconds < DateTimeOffset.MaxValue.ToUnixTimeSeconds() ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime : null;
}
