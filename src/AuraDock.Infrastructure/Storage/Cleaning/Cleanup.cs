using AuraDock.UseCases.Files.Trash;
using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Infrastructure.Storage.Cleaning;

public sealed class Cleanup(ITrash trash, IReadOnlyList<CleanupTarget> targets, TimeProvider clock) : ICleanup
{
    private const string TrashId = "trash";

    private static readonly HashSet<string> ProjectMarkers = new(StringComparer.OrdinalIgnoreCase)
        { ".git", "package.json", "pyproject.toml", "requirements.txt", "Dockerfile", "docker-compose.yml", "docker-compose.yaml", "compose.yml", "compose.yaml", ".env" };

    private static readonly HashSet<string> ProjectExtensions = new(StringComparer.OrdinalIgnoreCase) { ".sln", ".slnx", ".csproj" };

    public static IReadOnlyList<CleanupTarget> CreateDefaultTargets()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return
        [
            new("temp", T("Temporary files"), T("Leftovers not used for 7 days. Folders that look like projects are kept"), Path.GetTempPath(), TimeSpan.FromDays(7), false),
            new("crashes", T("Crash reports"), T("Records of apps that stopped working"), Path.Combine(local, "CrashDumps"), TimeSpan.Zero, true),
            new("reports", T("Windows error reports"), T("Already sent or discarded"), Path.Combine(local, @"Microsoft\Windows\WER"), TimeSpan.Zero, true),
            new("internet", T("Windows internet cache"), T("Used by old apps"), Path.Combine(local, @"Microsoft\Windows\INetCache"), TimeSpan.Zero, true),
            new("shaders", T("Video cache (DirectX)"), T("Games create it again when they open, which may be slower the first time"), Path.Combine(local, "D3DSCache"), TimeSpan.Zero, false),
            new("npm", T("npm cache"), T("The packages will be downloaded again when needed"), Path.Combine(local, "npm-cache"), TimeSpan.Zero, false),
            new("nuget", T("NuGet cache"), T("Only the download cache. The installed packages are kept"), Path.Combine(local, @"NuGet\v3-cache"), TimeSpan.Zero, false),
            new("pip", T("pip cache"), T("The packages will be downloaded again when needed"), Path.Combine(local, @"pip\Cache"), TimeSpan.Zero, false),
            new("yarn", T("Yarn cache"), T("The packages will be downloaded again when needed"), Path.Combine(local, @"Yarn\Cache"), TimeSpan.Zero, false),
            new("chrome", T("Chrome cache"), T("Passwords, history and logins are kept. Close the browser first"), Path.Combine(local, @"Google\Chrome\User Data\Default\Cache"), TimeSpan.Zero, false),
            new("edge", T("Edge cache"), T("Passwords, history and logins are kept. Close the browser first"), Path.Combine(local, @"Microsoft\Edge\User Data\Default\Cache"), TimeSpan.Zero, false),
            new("code", T("VS Code cache"), T("Settings and extensions are kept. Close the editor first"), Path.Combine(roaming, @"Code\Cache"), TimeSpan.Zero, false),
            new("codepackages", T("VS Code extension installers"), T("Already installed, kept for nothing"), Path.Combine(roaming, @"Code\CachedExtensionVSIXs"), TimeSpan.Zero, false),
            new("discord", T("Discord cache"), T("Pictures and videos already seen. Close the app first"), Path.Combine(roaming, @"discord\Cache"), TimeSpan.Zero, false),
            new("nvidia", T("Video cache (NVIDIA)"), T("Games create it again when they open, which may be slower the first time"), Path.Combine(local, @"NVIDIA\DXCache"), TimeSpan.Zero, false)
        ];
    }

    public Task<IReadOnlyList<CleanupItem>> MeasureAsync() => Task.Run(() =>
    {
        var items = targets
            .Select(target => new CleanupItem(target.Id, target.Name, target.Note, GetFiles(target).Sum(GetLength), target.IsRecommended))
            .Where(item => item.Bytes > 0)
            .ToList();
        var summary = trash.GetSummary();
        // Things in the bin may still be wanted, so emptying it is always a choice.
        if (!summary.IsEmpty) items.Insert(0, new CleanupItem(TrashId, T("Trash"), T("Deletes for good what is there"), summary.Bytes, false));
        return (IReadOnlyList<CleanupItem>)items;
    });

    public Task<CleanupResult> CleanAsync(IReadOnlyList<string> ids) => Task.Run(() =>
    {
        long freed = 0;
        var skipped = 0;
        if (ids.Contains(TrashId))
        {
            freed += trash.GetSummary().Bytes;
            trash.Empty();
        }
        foreach (var target in targets.Where(target => ids.Contains(target.Id)))
        {
            foreach (var file in GetFiles(target).ToList())
            {
                var length = GetLength(file);
                if (TryDelete(file)) freed += length;
                else skipped++;
            }
            RemoveEmptyFolders(target);
        }
        return new CleanupResult(freed, skipped);
    });

    // Links are never followed, because they can lead to files outside the cache.
    private IEnumerable<FileInfo> GetFiles(CleanupTarget target)
    {
        var root = new DirectoryInfo(target.Folder);
        if (!root.Exists || root.Attributes.HasFlag(FileAttributes.ReparsePoint)) return [];
        var limit = clock.GetUtcNow().UtcDateTime - target.MinimumAge;
        var loose = root.EnumerateFiles("*", GetOptions(false)).Where(file => !target.ChecksEachFolder || IsOlder(file, limit));
        return loose.Concat(GetFolders(target).SelectMany(folder => folder.EnumerateFiles("*", GetOptions(true))));
    }

    private List<DirectoryInfo> GetFolders(CleanupTarget target)
    {
        var limit = clock.GetUtcNow().UtcDateTime - target.MinimumAge;
        return new DirectoryInfo(target.Folder)
            .EnumerateDirectories("*", GetOptions(false))
            .Where(folder => !target.ChecksEachFolder || IsAbandoned(folder, limit))
            .ToList();
    }

    private static bool IsAbandoned(DirectoryInfo folder, DateTime limit) =>
        IsOlder(folder, limit) && folder.EnumerateFileSystemInfos("*", GetOptions(true)).All(item => IsOlder(item, limit) && !LooksLikeProject(item));

    private static bool IsOlder(FileSystemInfo item, DateTime limit) => item.LastWriteTimeUtc < limit && item.CreationTimeUtc < limit;

    private static bool LooksLikeProject(FileSystemInfo item) =>
        ProjectMarkers.Contains(item.Name) || ProjectExtensions.Contains(Path.GetExtension(item.Name));

    private void RemoveEmptyFolders(CleanupTarget target)
    {
        if (!Directory.Exists(target.Folder)) return;
        var folders = GetFolders(target)
            .SelectMany(folder => folder.EnumerateDirectories("*", GetOptions(true)).Append(folder))
            .OrderByDescending(folder => folder.FullName.Length)
            .ToList();
        foreach (var folder in folders)
        {
            try
            {
                // Without the recursive option, a folder that still has files is refused.
                folder.Delete(false);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

    private static bool TryDelete(FileInfo file)
    {
        try
        {
            file.Delete();
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static long GetLength(FileInfo file)
    {
        try
        {
            return file.Length;
        }
        catch (IOException)
        {
            return 0;
        }
    }

    private static EnumerationOptions GetOptions(bool isRecursive) => new() { IgnoreInaccessible = true, RecurseSubdirectories = isRecursive, AttributesToSkip = FileAttributes.ReparsePoint };
}
