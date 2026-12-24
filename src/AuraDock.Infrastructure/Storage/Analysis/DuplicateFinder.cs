using System.Security.Cryptography;
using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.Infrastructure.Storage.Analysis;

public sealed class DuplicateFinder : IDuplicateFinder
{
    private const long SmallestBytes = 5L * 1024 * 1024;
    private const int SampleBytes = 64 * 1024;
    private const int MaximumGroups = 30;

    // Copies inside these folders belong to programs, and removing one would break them.
    private static readonly HashSet<string> SkippedFolders = new(StringComparer.OrdinalIgnoreCase) { "AppData", "node_modules", ".git", ".venv", "venv", "bin", "obj", "Library" };

    // Most files already differ in size or in the beginning, and only the rest is read whole.
    public Task<IReadOnlyList<DuplicateGroup>> FindAsync(string root, CancellationToken cancellation) => Task.Run(() =>
    {
        var files = Search(new DirectoryInfo(root), cancellation).ToList();
        var groups = files
            .GroupBy(file => file.Length).Where(HasCopies)
            .SelectMany(group => group.GroupBy(file => Hash(file, SampleBytes, cancellation)).Where(sample => sample.Key.Length > 0 && HasCopies(sample)))
            .SelectMany(group => group.GroupBy(file => Hash(file, long.MaxValue, cancellation)).Where(whole => whole.Key.Length > 0 && HasCopies(whole)))
            .Select(group => new DuplicateGroup(group.First().Length, group.OrderBy(file => file.CreationTimeUtc).Select(file => new LargeFile(file.Name, file.FullName, file.Length, file.LastWriteTime)).ToList()))
            .OrderByDescending(group => group.WastedBytes)
            .Take(MaximumGroups)
            .ToList();
        return (IReadOnlyList<DuplicateGroup>)groups;
    }, cancellation);

    private static bool HasCopies<T>(IEnumerable<T> files) => files.Skip(1).Any();

    private static IEnumerable<FileInfo> Search(DirectoryInfo folder, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        foreach (var file in folder.EnumerateFiles("*", FileSearch.GetOptions(false)))
        {
            if (file.Length >= SmallestBytes && !FileSearch.IsOnlyInCloud(file)) yield return file;
        }
        foreach (var child in folder.EnumerateDirectories("*", FileSearch.GetOptions(false)).Where(child => !SkippedFolders.Contains(child.Name)))
        {
            foreach (var file in Search(child, cancellation)) yield return file;
        }
    }

    private static string Hash(FileInfo file, long limit, CancellationToken cancellation)
    {
        try
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            using var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1, FileOptions.SequentialScan);
            var buffer = new byte[1024 * 1024];
            while (limit > 0)
            {
                cancellation.ThrowIfCancellationRequested();
                var read = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, limit));
                if (read == 0) break;
                hash.AppendData(buffer, 0, read);
                limit -= read;
            }
            return Convert.ToHexString(hash.GetHashAndReset());
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return "";
        }
    }
}
