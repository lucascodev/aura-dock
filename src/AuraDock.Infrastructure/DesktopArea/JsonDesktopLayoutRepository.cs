using AuraDock.Domain.DesktopArea.Grid;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.DesktopArea;

namespace AuraDock.Infrastructure.DesktopArea;

public sealed class JsonDesktopLayoutRepository(ConfigurationFolder folder) : IDesktopLayoutRepository
{
    private readonly JsonStore store = new(folder, folder.DesktopLayoutFile);

    public IReadOnlyDictionary<string, GridCell> Load() => store.Read<Dictionary<string, GridCell>>() ?? [];

    public void Save(IReadOnlyDictionary<string, GridCell> cells) => store.Write(cells);
}
