using System.Text.Json;
using AuraDock.Domain.Docking;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.Infrastructure.Launcher;
using AuraDock.UseCases.Docking;

namespace AuraDock.Infrastructure.Docking;

public sealed class JsonDockEntryRepository(ConfigurationFolder folder, StartAppCatalog startApps) : IDockEntryRepository
{
    private const string OwnProcessName = "AuraDock";
    private const string RecycleBinTarget = "shell:RecycleBinFolder";
    private IReadOnlyList<DockItemDefinition> lastValid = DefaultApps.All;

    public IReadOnlyList<DockEntry> Load()
    {
        ReadDefinitions();
        return lastValid.Select(Resolve).OfType<DockEntry>().ToList();
    }

    public IReadOnlyList<DockItemDefinition> LoadDefinitions()
    {
        ReadDefinitions();
        return lastValid;
    }

    public void Save(IReadOnlyList<DockItemDefinition> definitions)
    {
        lastValid = definitions;
        try
        {
            File.WriteAllText(folder.AppsFile, JsonSerializer.Serialize(definitions, JsonConfiguration.CompactOptions));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            folder.Log($"apps.json não foi salvo: {exception.Message}");
        }
    }

    private void ReadDefinitions()
    {
        try
        {
            if (!File.Exists(folder.AppsFile))
            {
                File.WriteAllText(folder.AppsFile, JsonSerializer.Serialize(lastValid, JsonConfiguration.Options));
                return;
            }
            lastValid = JsonSerializer.Deserialize<List<DockItemDefinition>>(File.ReadAllText(folder.AppsFile), JsonConfiguration.Options) ?? lastValid;
        }
        catch (Exception exception) when (exception is JsonException or IOException)
        {
            folder.Log($"apps.json ignorado: {exception.Message}");
        }
    }

    public DockEntry? Resolve(DockItemDefinition definition) => definition.Kind switch
    {
        DockEntryKind.Separator => new DockEntry(DockEntryKind.Separator),
        DockEntryKind.StartMenu => new DockEntry(DockEntryKind.StartMenu, definition.Name),
        DockEntryKind.Files => new DockEntry(DockEntryKind.Files, definition.Name, OwnProcessName),
        DockEntryKind.Settings => new DockEntry(DockEntryKind.Settings, definition.Name),
        DockEntryKind.Terminal => new DockEntry(DockEntryKind.Terminal, definition.Name),
        DockEntryKind.RecycleBin => new DockEntry(DockEntryKind.RecycleBin, definition.Name, "", RecycleBinTarget, true, false),
        _ => ToApp(definition)
    };

    private DockEntry? ToApp(DockItemDefinition definition)
    {
        var target = GetTarget(definition);
        if (target is null)
        {
            folder.Log($"App não encontrado: {definition.Name}");
            return null;
        }
        return new DockEntry(DockEntryKind.App, definition.Name, definition.Process, target, definition.StartApp is not null, !definition.FullIcon);
    }

    private string? GetTarget(DockItemDefinition definition)
    {
        if (definition.StartApp is not null) return startApps.FindTarget(definition.StartApp);
        var path = Environment.ExpandEnvironmentVariables(definition.Path ?? "");
        return File.Exists(path) ? path : null;
    }
}
