using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Infrastructure.Computer.ScreenColors;

public sealed class JsonScreenColorSettingsRepository(ConfigurationFolder folder) : IScreenColorSettingsRepository
{
    private readonly JsonStore store = new(folder, folder.ScreenColorsFile);

    public ScreenColorSettings Load() => store.Read<ScreenColorSettings>() ?? new ScreenColorSettings();

    public void Save(ScreenColorSettings settings) => store.Write(settings);
}
