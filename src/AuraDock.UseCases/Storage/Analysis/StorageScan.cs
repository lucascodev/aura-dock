namespace AuraDock.UseCases.Storage.Analysis;

public sealed record StorageScan(IReadOnlyList<FolderUsage> Folders, IReadOnlyList<LargeFile> LargeFiles)
{
    public IReadOnlyList<CategoryUsage> Categories { get; init; } = [];
    public long TotalBytes => Folders.Sum(folder => folder.Bytes);
}
