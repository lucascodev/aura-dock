using AuraDock.Domain.DesktopArea.Grid;

namespace AuraDock.UseCases.DesktopArea;

public interface IDesktopLayoutRepository
{
    IReadOnlyDictionary<string, GridCell> Load();
    void Save(IReadOnlyDictionary<string, GridCell> cells);
}
