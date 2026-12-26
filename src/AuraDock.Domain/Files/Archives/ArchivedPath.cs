using AuraDock.Domain.Files.Renaming;

namespace AuraDock.Domain.Files.Archives;

// The names inside a compressed file were chosen by others, who could ask to write anywhere in the disk.
public static class ArchivedPath
{
    private const string Parent = "..";

    // Relative and with names that Windows accepts, so that it always stays inside the folder. Null when it asks to leave it.
    public static string? Clean(string name)
    {
        var parts = name.Split('/', '\\').Where(part => part is not ("" or ".")).ToList();
        return parts.Contains(Parent) ? null : string.Join('\\', parts.Select(FileName.Repair));
    }
}
