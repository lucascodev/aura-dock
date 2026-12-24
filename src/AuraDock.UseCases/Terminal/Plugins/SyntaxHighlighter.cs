using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Plugins;

public sealed class SyntaxHighlighter(KnownCommands known)
{
    public IReadOnlyList<Highlight> Highlight(string text, TerminalProfile profile)
    {
        var highlights = new List<Highlight>();
        foreach (var token in CommandTokenizer.Read(text, profile.Shell))
        {
            if (GetKind(token, text, profile) is { } kind) highlights.Add(new Highlight(token.Start, token.Length, kind));
        }
        return highlights;
    }

    private HighlightKind? GetKind(CommandToken token, string text, TerminalProfile profile) => token.Kind switch
    {
        TokenKind.Command => known.Contains(text.Substring(token.Start, token.Length), profile) ? HighlightKind.KnownCommand : HighlightKind.Command,
        TokenKind.Option => HighlightKind.Option,
        TokenKind.Text => HighlightKind.Text,
        TokenKind.Variable => HighlightKind.Variable,
        TokenKind.Operator => HighlightKind.Operator,
        TokenKind.Comment => HighlightKind.Comment,
        TokenKind.Number => HighlightKind.Number,
        _ => null
    };
}
