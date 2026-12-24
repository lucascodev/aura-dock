using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Commands;

public static class CommandTokenizer
{
    private const string Separators = "|&;<>(){}";
    private static readonly HashSet<string> Prefixes = new(StringComparer.OrdinalIgnoreCase) { "sudo", "time", "nohup", "env", "call", "if", "then", "else", "do", "while", "!" };

    public static IReadOnlyList<CommandToken> Read(string text, ShellKind shell)
    {
        var tokens = new List<CommandToken>();
        var expectsCommand = true;
        var position = 0;
        while (position < text.Length)
        {
            var start = position;
            var character = text[position];
            if (char.IsWhiteSpace(character))
            {
                position++;
                continue;
            }
            if (character == '#' && shell != ShellKind.Cmd && (start == 0 || char.IsWhiteSpace(text[start - 1])))
            {
                tokens.Add(new CommandToken(start, text.Length - start, TokenKind.Comment));
                break;
            }
            if (Separators.Contains(character))
            {
                while (position < text.Length && text[position] == character) position++;
                tokens.Add(new CommandToken(start, position - start, TokenKind.Operator));
                expectsCommand = character is not ('<' or '>');
                continue;
            }

            position = FindWordEnd(text, position, shell);
            var kind = Classify(text[start..position], expectsCommand, shell);
            tokens.Add(new CommandToken(start, position - start, kind));
            // A variable set before the command, as in NAME=value command, leaves the command still to come.
            var isPrefix = kind == TokenKind.Command && Prefixes.Contains(text[start..position]);
            expectsCommand = expectsCommand && (isPrefix || kind == TokenKind.Variable && shell == ShellKind.Bash && text[start..position].Contains('='));
        }
        return tokens;
    }

    private static int FindWordEnd(string text, int position, ShellKind shell)
    {
        var escape = shell switch
        {
            ShellKind.PowerShell => '`',
            ShellKind.Cmd => '^',
            _ => '\\'
        };
        var quote = '\0';
        for (; position < text.Length; position++)
        {
            var character = text[position];
            if (character == escape && quote != '\'')
            {
                position++;
            }
            else if (quote != '\0')
            {
                if (character == quote) quote = '\0';
            }
            else if (character == '"' || (character == '\'' && shell != ShellKind.Cmd))
            {
                quote = character;
            }
            else if (char.IsWhiteSpace(character) || Separators.Contains(character))
            {
                break;
            }
        }
        return Math.Min(position, text.Length);
    }

    private static TokenKind Classify(string word, bool expectsCommand, ShellKind shell)
    {
        if (expectsCommand && shell == ShellKind.Bash && IsAssignment(word)) return TokenKind.Variable;
        if (word[0] == '$' || (shell == ShellKind.Cmd && word.Length > 2 && word[0] == '%' && word[^1] == '%')) return TokenKind.Variable;
        if (word[0] is '"' or '\'') return TokenKind.Text;
        if (expectsCommand) return TokenKind.Command;
        if (word[0] == '-' || (shell == ShellKind.Cmd && word[0] == '/')) return TokenKind.Option;
        return double.TryParse(word, System.Globalization.CultureInfo.InvariantCulture, out _) ? TokenKind.Number : TokenKind.Argument;
    }

    private static bool IsAssignment(string word)
    {
        var equals = word.IndexOf('=');
        return equals > 0 && !char.IsDigit(word[0]) && word[..equals].All(character => char.IsLetterOrDigit(character) || character == '_');
    }
}
