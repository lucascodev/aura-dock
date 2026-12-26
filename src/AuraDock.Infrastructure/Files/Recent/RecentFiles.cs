using System.Collections.Concurrent;
using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.Infrastructure.Files.Tags;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Files.Recent;

// Windows keeps a link to each thing that was used, and the date of the link tells when.
public sealed class RecentFiles(string folder, Func<bool> isOn)
{
    private const int MaximumFiles = 100;

    // Reading hundreds of links takes most of a second, and almost all of them are the same the next time.
    private readonly ConcurrentDictionary<string, KnownLink> known = new();

    public RecentFiles() : this(Environment.GetFolderPath(Environment.SpecialFolder.Recent), RecentSetting.IsOn)
    {
    }

    public IReadOnlyList<Place> GetPlaces() => isOn() ? [new Place(LocationPath.GetName(LocationPath.Recent), LocationPath.Recent, PlaceKind.Recent)] : [];

    // The last used first.
    public IReadOnlyList<FileItem> GetItems(bool includeHidden)
    {
        if (!isOn() || !Directory.Exists(folder)) return [];
        var drives = new AnsweringDrives();
        return new DirectoryInfo(folder)
            .EnumerateFiles("*.lnk")
            .OrderByDescending(link => link.LastWriteTimeUtc)
            .Select(GetTarget)
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(path => CanLookFor(path) && drives.Has(path))
            .Select(path => new FileInfo(path))
            .Where(file => file.Exists && (includeHidden || !file.Attributes.HasFlag(FileAttributes.Hidden)))
            .Take(MaximumFiles)
            .Select(LocalItem.Create)
            .ToList();
    }

    // Windows only does this by itself for what is opened in the Explorer.
    public void Remember(string path)
    {
        if (isOn() && !FileKinds.IsApp(path)) Shell32.SHAddToRecentDocs(Shell32.RecentPath, path);
    }

    private string? GetTarget(FileInfo link)
    {
        if (known.TryGetValue(link.FullName, out var same) && same.UsedAt == link.LastWriteTimeUtc) return same.Target;
        var target = LinkTarget.Read(link.FullName);
        known[link.FullName] = new KnownLink(link.LastWriteTimeUtc, target);
        return target;
    }

    // Looking for a file of Linux would start the distribution only to show a list.
    private static bool CanLookFor(string path) => !TrashPath.IsInTrash(path) && !LocationPath.IsLinux(LocationPath.Normalize(path));
}
