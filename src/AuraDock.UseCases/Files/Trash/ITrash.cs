using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.UseCases.Files.Trash;

public interface ITrash
{
    TrashSummary GetSummary();
    IReadOnlyList<TrashItem> GetItems();
    void Restore(TrashItem item);
    void Empty();

    // Leaves out what is no longer there.
    Task<TransferResult> MoveToTrashAsync(IReadOnlyList<string> paths);
}
