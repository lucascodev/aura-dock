using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public sealed class SearchFolder(IFileSystem files)
{
    public const int MaximumResults = 1000;

    public Task<IReadOnlyList<FileItem>> ExecuteAsync(string path, string text, bool includeHidden, CancellationToken cancellation) => Task.Run(() =>
    {
        var found = new List<FileItem>();
        foreach (var item in files.Search(path, text, includeHidden))
        {
            cancellation.ThrowIfCancellationRequested();
            found.Add(item);
            if (found.Count == MaximumResults) break;
        }
        return (IReadOnlyList<FileItem>)found;
    }, cancellation);
}
