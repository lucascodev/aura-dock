namespace AuraDock.UseCases.Languages;

public interface ILanguageSettingsRepository
{
    LanguageSettings Load();
    void Save(LanguageSettings settings);
}
