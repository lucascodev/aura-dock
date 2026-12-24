using AuraDock.Domain.DesktopArea.Grid;
using AuraDock.Domain.Files;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.UseCases.DesktopArea;

// The desktop shows the personal folder and the one shared by all users, as Windows does.
public sealed class ReadDesktop(IFileSystem files, BrowseFolder browse)
{
    public IReadOnlyList<string> Folders => files.DesktopPaths;

    public async Task<IReadOnlyList<FileItem>> ExecuteAsync()
    {
        var contents = await Task.WhenAll(Folders.Select(folder => browse.ExecuteAsync(folder, false)));
        return contents.SelectMany(content => content.Items).ToList();
    }

    public static IReadOnlyList<FileItem> Sort(IReadOnlyList<FileItem> items, DesktopOrder order) => FileSorter.Sort(items, order switch
    {
        DesktopOrder.Type => FileSort.Type,
        DesktopOrder.Modified => FileSort.Modified,
        DesktopOrder.Size => FileSort.Size,
        _ => FileSort.Name
    });
}
