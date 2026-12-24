using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Plugins;

public sealed class TypoCorrector(KnownCommands known)
{
    private const int NotFoundInUnix = 127;
    private const int NotFoundInCmd = 9009;
    private const int ShortWord = 4;

    public string? Correct(CommandRecord record, TerminalProfile profile)
    {
        if (!record.HasFailed) return null;
        var tokens = CommandTokenizer.Read(record.Text, profile.Shell);
        if (tokens.Count == 0 || tokens[0].Kind != TokenKind.Command) return null;

        var name = record.Text.Substring(tokens[0].Start, tokens[0].Length);
        if (record.ExitCode is NotFoundInUnix or NotFoundInCmd) return Replace(record.Text, tokens[0], FindClosest(name, known.GetAll(profile)));

        // The program exists, but what comes after it may be the mistake, as in "git stauts".
        if (tokens.Count < 2 || tokens[1].Kind != TokenKind.Argument || !CommonTools.Subcommands.TryGetValue(name, out var options)) return null;
        var argument = record.Text.Substring(tokens[1].Start, tokens[1].Length);
        return options.Contains(argument) ? null : Replace(record.Text, tokens[1], FindClosest(argument, options));
    }

    private static string? Replace(string text, CommandToken token, string? replacement) =>
        replacement is null ? null : text[..token.Start] + replacement + text[token.End..];

    private static string? FindClosest(string word, IEnumerable<string> options)
    {
        var limit = word.Length <= ShortWord ? 1 : 2;
        string? best = null;
        var bestDistance = limit + 1;
        foreach (var option in options)
        {
            if (Math.Abs(option.Length - word.Length) > limit) continue;
            var distance = GetDistance(word.ToLowerInvariant(), option.ToLowerInvariant());
            if (distance is 0 || distance >= bestDistance) continue;
            best = option;
            bestDistance = distance;
        }
        return best;
    }

    // Two letters in the wrong order count as a single mistake.
    private static int GetDistance(string first, string second)
    {
        var distances = new int[first.Length + 1, second.Length + 1];
        for (var i = 0; i <= first.Length; i++) distances[i, 0] = i;
        for (var j = 0; j <= second.Length; j++) distances[0, j] = j;
        for (var i = 1; i <= first.Length; i++)
        {
            for (var j = 1; j <= second.Length; j++)
            {
                var cost = first[i - 1] == second[j - 1] ? 0 : 1;
                distances[i, j] = Math.Min(Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1), distances[i - 1, j - 1] + cost);
                if (i > 1 && j > 1 && first[i - 1] == second[j - 2] && first[i - 2] == second[j - 1]) distances[i, j] = Math.Min(distances[i, j], distances[i - 2, j - 2] + 1);
            }
        }
        return distances[first.Length, second.Length];
    }
}
