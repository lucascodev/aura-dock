using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AuraDock.Infrastructure.Tests.Languages;

// Finds each {languages:Text Close} and {languages:Text 'Close window'} of a XAML file.
internal static partial class ScreenTextReader
{
    private const string Mark = "{languages:Text";

    public static IEnumerable<string> Read(string screen) =>
        XDocument.Parse(screen).Descendants().Attributes().Select(attribute => attribute.Value).Where(value => value.Contains(Mark)).Select(ReadKey);

    private static string ReadKey(string value)
    {
        var match = Extension().Match(value);
        if (!match.Success) throw new FormatException($"Write a text of more than one word between quotes: {value}");
        var text = Escape().Replace(match.Groups["text"].Value, "$1");
        return match.Groups["context"].Success ? $"{text}|{match.Groups["context"].Value}" : text;
    }

    [GeneratedRegex(@"^\{languages:Text ('(?<text>(\\'|[^'])+)'|(?<text>\w+))(, *Context=(?<context>\w+))?\}$")]
    private static partial Regex Extension();

    [GeneratedRegex(@"\\(.)")]
    private static partial Regex Escape();
}
