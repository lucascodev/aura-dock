namespace AuraDock.UseCases.Files.Trash;

public interface ITrash
{
    TrashSummary GetSummary();
    IReadOnlyList<TrashItem> GetItems();
    void Restore(TrashItem item);
    void Empty();
    void MoveToTrash(string path);
}
