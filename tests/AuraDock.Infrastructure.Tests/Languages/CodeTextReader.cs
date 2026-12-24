using System.Text;
using System.Text.RegularExpressions;

namespace AuraDock.Infrastructure.Tests.Languages;

// Finds each T("…") of a C# file and writes its key as the app does: the values of T($"{count} items") become {0}, {1}…
internal static partial class CodeTextReader
{
    // Of \n and of \u2022.
    private const int SimpleLength = 2;
    private const int UnicodeLength = 6;

    public static IEnumerable<string> Read(string code) => Call().Matches(code).Select(call => ReadKey(code, call.Index + call.Length));

    private static string ReadKey(string code, int position)
    {
        var isTemplate = code[position] == '$';
        if (isTemplate) position++;
        if (code[position] != '"') throw new FormatException($"T() only takes a text written right there: {code.Substring(position, Math.Min(40, code.Length - position))}");
        var text = ReadLiteral(code, ref position, isTemplate);
        var context = Context().Match(code, position);
        return context.Success ? $"{text}|{context.Groups[1].Value}" : text;
    }

    // Leaves the position right after the closing quote.
    private static string ReadLiteral(string code, ref int position, bool isTemplate)
    {
        var text = new StringBuilder();
        var values = 0;
        position++;
        while (code[position] != '"')
        {
            if (code[position] == '\\')
            {
                var length = code[position + 1] == 'u' ? UnicodeLength : SimpleLength;
                text.Append(Regex.Unescape(code.Substring(position, length)));
                position += length;
            }
            else if (isTemplate && code[position] == '{')
            {
                SkipValue(code, ref position);
                text.Append('{').Append(values++).Append('}');
            }
            else
            {
                text.Append(code[position++]);
            }
        }
        position++;
        return text.ToString();
    }

    private static void SkipValue(string code, ref int position)
    {
        var depth = 0;
        do
        {
            if (code[position] == '"')
            {
                ReadLiteral(code, ref position, code[position - 1] == '$');
                continue;
            }
            if (code[position] == '\'')
            {
                position += code[position + 1] == '\\' ? 4 : 3;
                continue;
            }
            if (code[position] == '{') depth++;
            if (code[position] == '}') depth--;
            position++;
        }
        while (depth > 0);
    }

    [GeneratedRegex(@"(?<![\w""])T\((?!string |TextTemplate )")]
    private static partial Regex Call();

    [GeneratedRegex(@"\G\s*,\s*""([^""]+)""\s*\)")]
    private static partial Regex Context();
}
