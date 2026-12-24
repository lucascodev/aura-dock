using System.Globalization;
using System.Text.RegularExpressions;

namespace AuraDock.Domain.Common.Languages;

// The language belongs to the whole app, like the current culture of .NET, so there is one.
// It is chosen before the first window, because many texts are read only once.
public static partial class Translator
{
    private const char ContextMark = '|';
    private static Language current = Language.English;

    public static CultureInfo Culture => current.Culture;

    public static void Use(Language language) => current = language;

    // The context tells apart two translations of the same English: T("On", "feminine").
    public static string T(string text, string? context = null) => current.Texts.GetValueOrDefault(GetKey(text, context), text);

    public static string T(TextTemplate template, string? context = null) =>
        ValueMark().Replace(T(template.Text, context), mark => template.Values[int.Parse(mark.Groups[1].ValueSpan, CultureInfo.InvariantCulture)]);

    private static string GetKey(string text, string? context) => context is null ? text : $"{text}{ContextMark}{context}";

    [GeneratedRegex(@"\{(\d+)\}")]
    private static partial Regex ValueMark();
}
