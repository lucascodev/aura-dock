using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Languages;

namespace AuraDock.Infrastructure.Languages;

public sealed class JsonLanguageSettingsRepository(ConfigurationFolder folder) : ILanguageSettingsRepository
{
    private readonly JsonStore store = new(folder, folder.LanguageFile);

    public LanguageSettings Load() => store.Read<LanguageSettings>() ?? new LanguageSettings();

    public void Save(LanguageSettings settings) => store.Write(settings);
}
