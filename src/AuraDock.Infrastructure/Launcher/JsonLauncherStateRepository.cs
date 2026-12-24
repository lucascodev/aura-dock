using AuraDock.Domain.Launcher;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Infrastructure.Launcher;

public sealed class JsonLauncherStateRepository(ConfigurationFolder folder) : ILauncherStateRepository
{
    private readonly JsonStore store = new(folder, folder.LauncherStateFile);

    public LauncherState Load() => store.Read<LauncherState>() ?? new LauncherState();

    public void Save(LauncherState state) => store.Write(state);
}
