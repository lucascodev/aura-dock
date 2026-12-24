using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Terminal.Options;

namespace AuraDock.Infrastructure.Terminal;

public sealed class JsonTerminalSettingsRepository(ConfigurationFolder folder) : ITerminalSettingsRepository
{
    private readonly JsonStore store = new(folder, folder.TerminalFile);

    public TerminalSettings Load() => store.Read<TerminalSettings>() ?? new TerminalSettings();

    public void Save(TerminalSettings settings) => store.Write(settings);
}
