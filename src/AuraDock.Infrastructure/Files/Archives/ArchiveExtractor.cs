using AuraDock.Domain.Files.Archives;
using AuraDock.Infrastructure.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Archives;

// Writes only inside a new folder. Links are left out, because they could lead the next items to another place of the disk.
internal sealed class ArchiveExtractor(string target)
{
    // Where each item went, by the name that it has in the compressed file.
    private readonly Dictionary<string, string> written = [];

    public static void Extract(string archive, string target)
    {
        var parts = ArchiveParts.Find(archive);
        try
        {
            using var reader = ArchiveReader.Open(parts);
            new ArchiveExtractor(target).WriteAll(reader);
        }
        catch (InvalidDataException exception) when (ArchiveName.GetPart(Path.GetFileName(archive)) is not null)
        {
            throw ArchiveParts.CreateMissing(exception);
        }
    }

    private void WriteAll(ArchiveReader reader)
    {
        Directory.CreateDirectory(target);
        var hasItems = false;
        while (reader.MoveNext())
        {
            hasItems = true;
            Write(reader);
        }
        if (!hasItems) throw new InvalidDataException();
    }

    private void Write(ArchiveReader reader)
    {
        var same = reader.SameAs;
        if (same is null && !reader.IsFolder && !reader.IsFile) return;
        var relative = ArchivedPath.Clean(reader.Name) ?? throw new IOException(T("This file asks to write outside of its folder, which is not safe. Nothing was extracted."));
        if (reader.IsFolder)
        {
            Directory.CreateDirectory(Path.Combine(target, relative));
            return;
        }
        if (relative.Length == 0) throw new InvalidDataException();
        var path = FindPlace(reader.Name, relative);
        if (same is null) WriteContent(reader, path);
        else File.Copy(written.GetValueOrDefault(same) ?? throw new InvalidDataException(), path);
        written[reader.Name] = path;
    }

    // An item that appears again is a newer version of itself. Others whose names are only the same for Windows are all kept.
    private string FindPlace(string name, string relative)
    {
        if (written.TryGetValue(name, out var previous))
        {
            File.Delete(previous);
            return previous;
        }
        var path = Path.Combine(target, relative);
        var folder = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(folder);
        return AvailablePath.Find(folder, Path.GetFileNameWithoutExtension(path), Path.GetExtension(path));
    }

    private static void WriteContent(ArchiveReader reader, string path)
    {
        using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write)) reader.CopyTo(file);
        if (reader.ModifiedAt is { } date) File.SetLastWriteTimeUtc(path, date);
    }
}
