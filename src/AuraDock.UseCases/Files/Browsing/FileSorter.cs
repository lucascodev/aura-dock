using System.Globalization;
using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public static class FileSorter
{
    private static readonly StringComparer NameOrder = StringComparer.Create(CultureInfo.CurrentCulture, CompareOptions.IgnoreCase | CompareOptions.NumericOrdering);

    public static IReadOnlyList<FileItem> Sort(IEnumerable<FileItem> items, FileSort sort, bool isReversed = false, Func<FileItem, long?>? getFolderSize = null)
    {
        var byName = items.OrderBy(item => item.Name, NameOrder);
        IEnumerable<FileItem> sorted = sort switch
        {
            FileSort.Modified => byName.OrderByDescending(item => item.ModifiedAt),
            FileSort.Size => byName.OrderByDescending(item => getFolderSize?.Invoke(item) ?? item.Size),
            FileSort.Type => byName.OrderBy(item => item.IsFolder ? "" : Path.GetExtension(item.Name), StringComparer.OrdinalIgnoreCase),
            FileSort.Used => items,
            _ => byName
        };
        if (isReversed) sorted = sorted.Reverse();
        // Folders stay on top in both directions, as people expect from the list.
        return sorted.OrderByDescending(item => item.IsFolder).ToList();
    }
}
