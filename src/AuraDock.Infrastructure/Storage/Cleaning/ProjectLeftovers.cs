using AuraDock.Infrastructure.Storage.Analysis;
using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Infrastructure.Storage.Cleaning;

public sealed class ProjectLeftovers : IProjectLeftovers
{
    private const int MaximumDepth = 8;
    private const long SmallestBytes = 1024 * 1024;
    private static readonly string[] UsualNames = ["projects", "projetos", "dev", "repos", "source", "src", "code", "workspace", "git"];

    public IReadOnlyList<string> GetUsualFolders()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var parents = DriveInfo.GetDrives().Where(drive => drive.DriveType == DriveType.Fixed && drive.IsReady).Select(drive => drive.Name)
            .Append(home)
            .Append(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
        return parents
            .SelectMany(parent => UsualNames.Select(name => Path.Combine(parent, name)))
            .Where(Directory.Exists)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public Task<IReadOnlyList<ProjectLeftover>> FindAsync(IReadOnlyList<string> roots, CancellationToken cancellation) => Task.Run(() =>
    {
        var found = new List<ProjectLeftover>();
        foreach (var root in roots) Search(new DirectoryInfo(root), 0, found, cancellation);
        return (IReadOnlyList<ProjectLeftover>)found.DistinctBy(leftover => leftover.Path, StringComparer.OrdinalIgnoreCase).OrderByDescending(leftover => leftover.Bytes).ToList();
    }, cancellation);

    public Task<int> DeleteAsync(ProjectLeftover leftover) => Task.Run(() =>
    {
        var folder = new DirectoryInfo(leftover.Path);
        // The disk may have changed since the search.
        if (!folder.Exists || folder.Parent is not { } project || folder.Attributes.HasFlag(FileAttributes.ReparsePoint) || !LeftoverRules.IsLeftover(folder.Name, ReadNames(project)))
        {
            throw new InvalidOperationException(T("This folder changed since the search. Search again."));
        }
        return Delete(folder);
    });

    private static void Search(DirectoryInfo folder, int depth, List<ProjectLeftover> found, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (depth > MaximumDepth) return;
        var children = folder.EnumerateDirectories("*", FileSearch.GetOptions(false)).ToList();
        if (children.Count == 0) return;
        var names = ReadNames(folder);
        foreach (var child in children)
        {
            if (child.Name.Equals(".git", StringComparison.OrdinalIgnoreCase)) continue;
            if (!LeftoverRules.IsLeftover(child.Name, names))
            {
                Search(child, depth + 1, found, cancellation);
                continue;
            }
            var bytes = Measure(child, cancellation);
            if (bytes >= SmallestBytes) found.Add(new ProjectLeftover(child.FullName, folder.Name, child.Name, bytes, ReadLastChange(folder, names)));
        }
    }

    private static List<string> ReadNames(DirectoryInfo folder) => folder.EnumerateFileSystemInfos("*", FileSearch.GetOptions(false)).Select(item => item.Name).ToList();

    private static long Measure(DirectoryInfo folder, CancellationToken cancellation)
    {
        long total = 0;
        foreach (var file in folder.EnumerateFiles("*", FileSearch.GetOptions(true)))
        {
            cancellation.ThrowIfCancellationRequested();
            total += file.Length;
        }
        return total;
    }

    // What the tools create says nothing about when the person worked on the project.
    private static DateTime ReadLastChange(DirectoryInfo project, List<string> names) => project
        .EnumerateFileSystemInfos("*", FileSearch.GetOptions(false))
        .Where(item => !LeftoverRules.IsLeftover(item.Name, names))
        .Select(item => item.LastWriteTime)
        .DefaultIfEmpty(project.LastWriteTime)
        .Max();

    private static int Delete(DirectoryInfo folder)
    {
        var kept = 0;
        foreach (var item in folder.EnumerateFileSystemInfos("*", new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = 0 }))
        {
            // Of a link only the link itself goes away, never what it points to.
            if (item is DirectoryInfo child && !child.Attributes.HasFlag(FileAttributes.ReparsePoint)) kept += Delete(child);
            else if (!TryDelete(item)) kept++;
        }
        if (kept == 0 && !TryDelete(folder)) kept++;
        return kept;
    }

    private static bool TryDelete(FileSystemInfo item)
    {
        try
        {
            if (item.Attributes.HasFlag(FileAttributes.ReadOnly)) item.Attributes &= ~FileAttributes.ReadOnly;
            item.Delete();
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
