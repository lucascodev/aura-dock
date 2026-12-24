using System.Globalization;
using AuraDock.Domain.Common.Languages;
using AuraDock.UseCases.Languages;

namespace AuraDock.Tests.Languages;

public sealed class AppLanguageTests : IDisposable
{
    private readonly AppLanguage language = new(new CatalogStub(), new RepositoryStub(), CultureInfo.GetCultureInfo("pt-BR"));

    [Fact]
    public void StartsInTheLanguageOfWindows()
    {
        language.Apply();

        Assert.Equal("pt-BR", Translator.Culture.Name);
    }

    [Fact]
    public void ANewChoiceWaitsForTheNextStart()
    {
        language.Apply();
        language.Chosen = "en";

        Assert.Equal("pt-BR", Translator.Culture.Name);
        language.Apply();
        Assert.Equal("en-US", Translator.Culture.Name);
    }

    [Fact]
    public void FollowingWindowsOrChoosingTheSameLanguageChangesNothing()
    {
        language.Apply();

        Assert.True(language.IsInUse(""));
        Assert.True(language.IsInUse("pt-BR"));
        Assert.False(language.IsInUse("en"));
    }

    public void Dispose() => Translator.Use(Language.English);

    private sealed class CatalogStub : ILanguageCatalog
    {
        public IReadOnlyList<LanguageOption> Options { get; } = [new("en", "English"), new("pt-BR", "Português (Brasil)")];

        public Language Get(string code) => code == "en" ? Language.English : new Language(CultureInfo.GetCultureInfo(code), new Dictionary<string, string>());
    }

    private sealed class RepositoryStub : ILanguageSettingsRepository
    {
        private LanguageSettings settings = new();

        public LanguageSettings Load() => settings;

        public void Save(LanguageSettings settings) => this.settings = settings;
    }
}
