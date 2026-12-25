using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;

namespace AuraDock.UseCases.Files.Details;

public sealed class MeasureSelection(IFileTools tools)
{
    private const int LargestCount = 8;

    // The progress is the total so far, because large folders take a while.
    public async Task<SelectionSize> ExecuteAsync(IReadOnlyList<FileItem> items, IProgress<long>? progress, CancellationToken cancellation)
    {
        var measured = new List<MeasuredItem>();
        long bytes = 0;
        var files = 0;
        var folders = 0;
        var unread = 0;
        foreach (var item in WithoutNested(items))
        {
            cancellation.ThrowIfCancellationRequested();
            if (await TryMeasureAsync(item, cancellation) is not { } size)
            {
                unread++;
                continue;
            }
            bytes += size.Bytes;
            files += size.Files;
            folders += size.Folders;
            measured.Add(new MeasuredItem(item.Name, size.Bytes));
            if (item.IsFolder) progress?.Report(bytes);
        }
        return new SelectionSize(bytes, files, folders, measured.OrderByDescending(item => item.Bytes).Take(LargestCount).ToList(), unread);
    }

    private async Task<FolderSize?> TryMeasureAsync(FileItem item, CancellationToken cancellation)
    {
        if (!item.IsFolder) return new FolderSize(item.Size, 1, 0);
        try
        {
            var content = await tools.MeasureAsync(item.FullPath, cancellation);
            return content with { Folders = content.Folders + 1 };
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // One folder that is gone or closed to the person does not hide the size of the others.
            return null;
        }
    }

    // A search can show a folder and what is inside it, which would count twice.
    private static IEnumerable<FileItem> WithoutNested(IReadOnlyList<FileItem> items)
    {
        var folders = items.Where(item => item.IsFolder).Select(item => item.FullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return items.Where(item => !HasParentIn(folders, item.FullPath));
    }

    private static bool HasParentIn(HashSet<string> folders, string path)
    {
        for (var parent = LocationPath.GetParent(path); parent is not null; parent = LocationPath.GetParent(parent))
        {
            if (folders.Contains(parent)) return true;
        }
        return false;
    }
}
