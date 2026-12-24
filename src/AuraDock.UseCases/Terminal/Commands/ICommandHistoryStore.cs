namespace AuraDock.UseCases.Terminal.Commands;

public interface ICommandHistoryStore
{
    IReadOnlyList<HistoryEntry> Load();
    void Save(IReadOnlyList<HistoryEntry> entries);
}
