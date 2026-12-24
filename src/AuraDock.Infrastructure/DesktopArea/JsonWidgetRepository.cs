using AuraDock.Domain.DesktopArea.Widgets;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.DesktopArea;

namespace AuraDock.Infrastructure.DesktopArea;

public sealed class JsonWidgetRepository(ConfigurationFolder folder) : IWidgetRepository
{
    // The notes live in this file.
    private readonly JsonStore store = new(folder, folder.WidgetsFile) { KeepsCopy = true };

    public IReadOnlyList<WidgetPlacement>? Load() => store.Read<List<WidgetPlacement>>();

    public void Save(IReadOnlyList<WidgetPlacement> widgets) => store.Write(widgets);
}
