using AuraDock.Domain.Common.Languages;

namespace AuraDock.UseCases.Languages;

public interface ILanguageCatalog
{
    IReadOnlyList<LanguageOption> Options { get; }
    Language Get(string code);
}
