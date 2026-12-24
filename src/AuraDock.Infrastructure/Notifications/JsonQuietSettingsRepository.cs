using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Infrastructure.Notifications;

public sealed class JsonQuietSettingsRepository(ConfigurationFolder folder) : IQuietSettingsRepository
{
    private readonly JsonStore store = new(folder, folder.QuietFile);

    public QuietSettings Load() => store.Read<QuietSettings>() ?? new QuietSettings();

    public void Save(QuietSettings settings) => store.Write(settings);
}
