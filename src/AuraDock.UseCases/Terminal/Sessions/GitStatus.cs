namespace AuraDock.UseCases.Terminal.Sessions;

public sealed record GitStatus(string Branch, int Changes, int Ahead, int Behind)
{
    // Reads the answer of "git status --porcelain=v2 --branch".
    public static GitStatus? Parse(string output)
    {
        var branch = "";
        var commit = "";
        var (changes, ahead, behind) = (0, 0, 0);
        foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (line.StartsWith("# branch.head ", StringComparison.Ordinal)) branch = line[14..];
            else if (line.StartsWith("# branch.oid ", StringComparison.Ordinal)) commit = line[13..];
            else if (line.StartsWith("# branch.ab ", StringComparison.Ordinal) && line[12..].Split(' ') is [var first, var second])
            {
                int.TryParse(first.TrimStart('+'), out ahead);
                int.TryParse(second.TrimStart('-'), out behind);
            }
            else if (line[0] != '#') changes++;
        }
        if (branch.Length == 0) return null;
        return new GitStatus(branch == "(detached)" ? commit[..Math.Min(7, commit.Length)] : branch, changes, ahead, behind);
    }
}
