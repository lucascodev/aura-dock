using System.Globalization;
using AuraDock.Domain.Common.Languages;

namespace AuraDock.UseCases.Languages;

public sealed class AppLanguage(ILanguageCatalog catalog, ILanguageSettingsRepository repository, CultureInfo windows)
{
    private string applied = "";

    public IReadOnlyList<LanguageOption> Options => catalog.Options;

    // Empty follows Windows. A new choice waits for the next start.
    public string Chosen
    {
        get => repository.Load().Code;
        set => repository.Save(new LanguageSettings { Code = value });
    }

    public void Apply()
    {
        applied = GetCode(Chosen);
        Translator.Use(catalog.Get(applied));
    }

    // Following Windows and choosing the language of Windows show the same thing.
    public bool IsInUse(string choice) => GetCode(choice) == applied;

    private string GetCode(string choice) => LanguageMatch.Find(Options, choice, windows).Code;
}
