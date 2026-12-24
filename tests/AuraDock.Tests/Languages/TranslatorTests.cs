using System.Globalization;
using AuraDock.Domain.Common.Languages;

namespace AuraDock.Tests.Languages;

public sealed class TranslatorTests : IDisposable
{
    public TranslatorTests() => Translator.Use(new Language(CultureInfo.GetCultureInfo("pt-BR"), new Dictionary<string, string>
    {
        ["Close"] = "Fechar",
        ["On"] = "Ligado",
        ["On|feminine"] = "Ligada",
        ["{0} of {1}"] = "de {1}, {0}"
    }));

    [Fact]
    public void TranslatesAText() => Assert.Equal("Fechar", Translator.T("Close"));

    [Fact]
    public void KeepsTheEnglishOfATextWithoutTranslation() => Assert.Equal("Open", Translator.T("Open"));

    [Fact]
    public void TellsApartTheSameEnglishByItsContext()
    {
        Assert.Equal("Ligado", Translator.T("On"));
        Assert.Equal("Ligada", Translator.T("On", "feminine"));
    }

    [Fact]
    public void PutsTheValuesWhereTheTranslationWantsThem()
    {
        var (used, total) = (3, 8);

        Assert.Equal("de 8, 3", Translator.T($"{used} of {total}"));
    }

    [Fact]
    public void DoesNotReplaceMarksThatCameInsideAValue()
    {
        var (name, total) = ("{1}", 8);

        Assert.Equal("de 8, {1}", Translator.T($"{name} of {total}"));
    }

    [Fact]
    public void EnglishNeedsNoDictionary()
    {
        Translator.Use(Language.English);

        Assert.Equal("Close", Translator.T("Close"));
        Assert.Equal("On", Translator.T("On", "feminine"));
    }

    public void Dispose() => Translator.Use(Language.English);
}
