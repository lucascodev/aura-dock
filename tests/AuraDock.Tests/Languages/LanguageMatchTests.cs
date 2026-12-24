using System.Globalization;
using AuraDock.UseCases.Languages;

namespace AuraDock.Tests.Languages;

public sealed class LanguageMatchTests
{
    private static readonly IReadOnlyList<LanguageOption> Options = [new("en", "English"), new("pt-BR", "Português (Brasil)")];

    [Theory]
    [InlineData("", "pt-BR", "pt-BR")]
    [InlineData("", "pt-PT", "pt-BR")]
    [InlineData("", "en-GB", "en")]
    [InlineData("", "ja-JP", "en")]
    [InlineData("en", "pt-BR", "en")]
    [InlineData("pt-BR", "en-US", "pt-BR")]
    [InlineData("xx", "pt-BR", "pt-BR")]
    public void UsesTheChoiceAndThenTheLanguageOfWindows(string chosen, string windows, string expected) =>
        Assert.Equal(expected, LanguageMatch.Find(Options, chosen, CultureInfo.GetCultureInfo(windows)).Code);
}
