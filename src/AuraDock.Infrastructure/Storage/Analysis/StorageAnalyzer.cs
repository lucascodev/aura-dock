using System.Collections.Concurrent;
using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.Infrastructure.Storage.Analysis;

public sealed class StorageAnalyzer : IStorageAnalyzer
{
    private const long LargeFileBytes = 200L * 1024 * 1024;
    private const int MaximumLargeFiles = 40;

    public IReadOnlyList<StorageDrive> GetDrives() => DriveInfo.GetDrives()
        .Where(drive => drive.DriveType is DriveType.Fixed or DriveType.Removable && drive.IsReady)
        .Select(drive => new StorageDrive(drive.Name, drive.TotalSize, drive.AvailableFreeSpace))
        .ToList();

    public Task<StorageScan> ScanAsync(string root, CancellationToken cancellation) => Task.Run(() =>
    {
        var folders = new ConcurrentBag<FolderUsage>();
        var largeFiles = new ConcurrentBag<LargeFile>();
        var categories = new long[Enum.GetValues<FileCategory>().Length];
        var options = new ParallelOptions { CancellationToken = cancellation, MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };
        Parallel.ForEach(new DirectoryInfo(root).EnumerateDirectories("*", FileSearch.GetOptions(false)), options, folder =>
        {
            var bytes = Measure(folder, true, largeFiles, categories, cancellation);
            if (bytes > 0) folders.Add(new FolderUsage(folder.Name, folder.FullName, bytes));
        });
        var loose = Measure(new DirectoryInfo(root), false, largeFiles, categories, cancellation);
        if (loose > 0) folders.Add(new FolderUsage("Arquivos soltos", root, loose) { HasInside = false });
        return new StorageScan(
            folders.OrderByDescending(folder => folder.Bytes).ToList(),
            largeFiles.OrderByDescending(file => file.Bytes).Take(MaximumLargeFiles).ToList())
        {
            Categories = categories.Select((bytes, index) => new CategoryUsage((FileCategory)index, bytes)).Where(usage => usage.Bytes > 0).OrderByDescending(usage => usage.Bytes).ToList()
        };
    }, cancellation);

    private static long Measure(DirectoryInfo folder, bool isRecursive, ConcurrentBag<LargeFile> largeFiles, long[] categories, CancellationToken cancellation)
    {
        long total = 0;
        var own = new long[categories.Length];
        foreach (var file in folder.EnumerateFiles("*", FileSearch.GetOptions(isRecursive)))
        {
            cancellation.ThrowIfCancellationRequested();
            if (FileSearch.IsOnlyInCloud(file)) continue;
            total += file.Length;
            own[(int)FileCategories.Find(file.Extension)] += file.Length;
            if (file.Length >= LargeFileBytes) largeFiles.Add(new LargeFile(file.Name, file.FullName, file.Length, file.LastWriteTime));
        }
        for (var index = 0; index < own.Length; index++) Interlocked.Add(ref categories[index], own[index]);
        return total;
    }
}
