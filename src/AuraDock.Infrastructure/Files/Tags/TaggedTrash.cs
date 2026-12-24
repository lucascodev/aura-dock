using AuraDock.UseCases.Files.Tags;
using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Infrastructure.Files.Tags;

public sealed class TaggedTrash(ITrash trash, FileTags tags) : ITrash
{
    public TrashSummary GetSummary() => trash.GetSummary();

    public IReadOnlyList<TrashItem> GetItems() => trash.GetItems();

    public void Restore(TrashItem item)
    {
        trash.Restore(item);
        var restored = Path.Combine(item.OriginalFolder, GetName(item));
        if (Path.Exists(restored) && !Path.Exists(item.Path)) tags.Move([new TransferredItem(item.Path, restored)]);
    }

    public void Empty()
    {
        trash.Empty();
        tags.Forget(path => TrashPath.IsInTrash(path) && !Path.Exists(path));
    }

    public async Task<TransferResult> MoveToTrashAsync(IReadOnlyList<string> paths)
    {
        var result = await trash.MoveToTrashAsync(paths).ConfigureAwait(false);
        tags.Move(result.Items);
        return result;
    }

    // Windows hides the extension in the name when the person asked for it.
    private static string GetName(TrashItem item)
    {
        var extension = item.IsFolder ? "" : Path.GetExtension(item.Path);
        return item.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ? item.Name : item.Name + extension;
    }
}
