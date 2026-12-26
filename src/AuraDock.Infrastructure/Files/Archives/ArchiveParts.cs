using AuraDock.Domain.Files.Archives;

namespace AuraDock.Infrastructure.Files.Archives;

// A large .rar may come divided, and any of its parts opens all of them.
internal static class ArchiveParts
{
    public static IReadOnlyList<string> Find(string archive)
    {
        var name = Path.GetFileName(archive);
        if (ArchiveName.GetPart(name) is null) return [archive];
        var parts = Directory.EnumerateFiles(Path.GetDirectoryName(archive)!)
            .Select(path => (Path: path, Number: ArchiveName.GetPart(Path.GetFileName(path))))
            .Where(part => part.Number is not null && ArchiveName.GetFolderName(Path.GetFileName(part.Path)).Equals(ArchiveName.GetFolderName(name), StringComparison.OrdinalIgnoreCase))
            .OrderBy(part => part.Number)
            .ToList();
        // The library does not notice a part that is missing, and would give files without their end.
        if (parts.Where((part, index) => part.Number != index + 1).Any()) throw CreateMissing();
        return parts.Select(part => part.Path).ToList();
    }

    public static IOException CreateMissing(Exception? cause = null) => new(T("A part of this file is missing or damaged. Put all of the parts in the same folder and try again."), cause);
}
