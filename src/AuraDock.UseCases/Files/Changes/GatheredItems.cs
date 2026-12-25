using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.UseCases.Files.Changes;

// Items that went to a folder made for them.
internal sealed class GatheredItems(string folder, IFileChange moved, IFileSystem files, ITrash trash) : IFileChange
{
    public ChangeKind Kind => ChangeKind.Gather;

    public async Task<IFileChange?> UndoAsync()
    {
        if (await moved.UndoAsync().ConfigureAwait(false) is { } left) return new GatheredItems(folder, left, files, trash);
        await RemoveIfEmptyAsync(folder, files, trash).ConfigureAwait(false);
        return null;
    }

    // The person may have put something else in it.
    public static async Task RemoveIfEmptyAsync(string folder, IFileSystem files, ITrash trash)
    {
        if (files.List(folder, true).Count == 0) await trash.MoveToTrashAsync([folder]).ConfigureAwait(false);
    }
}
