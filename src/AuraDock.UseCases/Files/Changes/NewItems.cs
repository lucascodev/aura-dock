using AuraDock.UseCases.Files.Trash;

namespace AuraDock.UseCases.Files.Changes;

// They go to the trash and are not erased, because the person may have changed them in the meantime.
internal sealed class NewItems(ChangeKind kind, IReadOnlyList<string> paths, ITrash trash) : IFileChange
{
    public ChangeKind Kind => kind;

    public async Task<IFileChange?> UndoAsync()
    {
        var result = await trash.MoveToTrashAsync(paths).ConfigureAwait(false);
        if (!result.WasStopped) return null;
        var removed = result.Items.Select(item => item.From).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var left = paths.Where(path => !removed.Contains(path)).ToList();
        return left.Count > 0 ? new NewItems(kind, left, trash) : null;
    }
}
