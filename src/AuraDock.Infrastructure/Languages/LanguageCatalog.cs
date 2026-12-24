using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;
using AuraDock.Domain.Common.Languages;
using AuraDock.UseCases.Languages;

namespace AuraDock.Infrastructure.Languages;

// The dictionaries are inside the program, so that an update never leaves an old one behind.
public sealed class LanguageCatalog : ILanguageCatalog
{
    private const string EnglishCode = "en";

    // The first one is used when none matches Windows.
    public IReadOnlyList<LanguageOption> Options { get; } = [new(EnglishCode, "English"), new("pt-BR", "Português (Brasil)")];

    public Language Get(string code) => code == EnglishCode ? Language.English : new Language(CultureInfo.GetCultureInfo(code), Read(code));

    public IReadOnlyList<string> GetTranslations(string english) =>
        Options.Select(option => Get(option.Code).Texts.GetValueOrDefault(english, english)).ToList();

    private static FrozenDictionary<string, string> Read(string code)
    {
        using var stream = typeof(LanguageCatalog).Assembly.GetManifestResourceStream($"{code}.json")
            ?? throw new InvalidOperationException($"There is no dictionary for {code}.");
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream)!.ToFrozenDictionary();
    }
}
