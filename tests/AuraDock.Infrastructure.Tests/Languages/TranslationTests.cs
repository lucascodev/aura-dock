using System.Text.RegularExpressions;
using AuraDock.Infrastructure.Languages;

namespace AuraDock.Infrastructure.Tests.Languages;

// Compares the texts of the source code with each dictionary.
public sealed partial class TranslationTests
{
    // Where T is made, and not used.
    private static readonly string[] OwnFiles = ["Translator.cs", "TextTemplate.cs", "TextExtension.cs"];

    private static readonly IReadOnlyList<SourceText> Used =
    [
        ..Read(".cs", CodeTextReader.Read),
        ..Read(".xaml", ScreenTextReader.Read)
    ];

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Dictionaries = ReadDictionaries();

    [Fact]
    public void EveryTextHasATranslation() => Assert.All(Dictionaries, dictionary =>
        Assert.Empty(Used.Where(text => !dictionary.Value.ContainsKey(text.Key)).Select(text => $"{dictionary.Key}: {text.Key} ({text.Place})")));

    [Fact]
    public void NoTranslationIsLeftOver()
    {
        var keys = Used.Select(text => text.Key).ToHashSet();

        Assert.All(Dictionaries, dictionary => Assert.Empty(dictionary.Value.Keys.Where(key => !keys.Contains(key)).Select(key => $"{dictionary.Key}: {key}")));
    }

    [Fact]
    public void EveryTranslationHasTheSameValues() => Assert.All(Dictionaries, dictionary =>
        Assert.Empty(dictionary.Value.Where(text => !GetValues(text.Key).SetEquals(GetValues(text.Value))).Select(text => $"{dictionary.Key}: {text.Key}")));

    [Fact]
    public void NoTranslationIsEmpty() => Assert.All(Dictionaries, dictionary =>
        Assert.Empty(dictionary.Value.Where(text => string.IsNullOrWhiteSpace(text.Value)).Select(text => $"{dictionary.Key}: {text.Key}")));

    private static IEnumerable<SourceText> Read(string extension, Func<string, IEnumerable<string>> read) =>
        from path in SourceFolder.GetFiles(extension)
        where !OwnFiles.Contains(Path.GetFileName(path))
        from key in read(File.ReadAllText(path))
        select new SourceText(key, Path.GetRelativePath(SourceFolder.Root, path));

    private static Dictionary<string, IReadOnlyDictionary<string, string>> ReadDictionaries()
    {
        var catalog = new LanguageCatalog();
        return catalog.Options.Skip(1).ToDictionary(option => option.Code, option => catalog.Get(option.Code).Texts);
    }

    private static HashSet<string> GetValues(string text) => ValueMark().Matches(text).Select(mark => mark.Value).ToHashSet();

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex ValueMark();
}
