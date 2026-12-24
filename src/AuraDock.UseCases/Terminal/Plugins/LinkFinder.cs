using System.Text.RegularExpressions;

namespace AuraDock.UseCases.Terminal.Plugins;

public static partial class LinkFinder
{
    private const string TrailingPunctuation = ".,;:!?'\"";

    public static TerminalLink? FindAt(string line, int position)
    {
        foreach (Match match in Addresses().Matches(line))
        {
            var text = Trim(match.Value);
            if (position >= match.Index && position < match.Index + text.Length) return new TerminalLink(match.Index, text.Length, text);
        }
        return null;
    }

    // A closing bracket is part of the address only when it was opened inside it.
    private static string Trim(string address)
    {
        while (address.Length > 0)
        {
            var last = address[^1];
            var isUnbalanced = last == ')' && address.Count(character => character == ')') > address.Count(character => character == '(');
            if (!TrailingPunctuation.Contains(last) && !isUnbalanced) break;
            address = address[..^1];
        }
        return address;
    }

    [GeneratedRegex(@"https?://[^\s<>""'`|]+|\b[a-zA-Z]:\\[^\s<>""'|?*:]+", RegexOptions.CultureInvariant)]
    private static partial Regex Addresses();
}
