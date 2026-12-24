using AuraDock.Domain.Docking;

namespace AuraDock.UseCases.Docking;

public interface IDockEntryRepository
{
    IReadOnlyList<DockEntry> Load();
    IReadOnlyList<DockItemDefinition> LoadDefinitions();
    DockEntry? Resolve(DockItemDefinition definition);
    void Save(IReadOnlyList<DockItemDefinition> definitions);
}
