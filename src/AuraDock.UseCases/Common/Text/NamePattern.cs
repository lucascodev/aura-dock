using System.Globalization;
using System.IO.Enumeration;
using System.Text;

namespace AuraDock.UseCases.Common.Text;

// Finds names with "*.jpg", "trip?.png" or several of them, separated by a semicolon.
public sealed class NamePattern(string text)
{
    private const char Separator = ';';
    private static readonly char[] Wildcards = ['*', '?'];

    private readonly IReadOnlyList<string> parts = text.Split(Separator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(CreatePart).ToList();

    public bool Matches(string name)
    {
        var plain = RemoveAccents(name);
        return parts.Any(part => FileSystemName.MatchesSimpleExpression(part, plain));
    }

    // Without a wildcard, a piece of the name is enough.
    private static string CreatePart(string part)
    {
        var plain = RemoveAccents(part);
        return plain.IndexOfAny(Wildcards) < 0 ? $"*{plain}*" : plain;
    }

    // As in the search, "ferias*" finds "Férias 2026".
    private static string RemoveAccents(string value) =>
        string.Concat(value.Normalize(NormalizationForm.FormD).Where(letter => CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark));
}
