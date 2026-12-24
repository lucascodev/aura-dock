namespace AuraDock.UseCases.Terminal.Sessions;

public static class GitFilters
{
    // Each line of the answer begins with where the setting is: system, global, local or worktree.
    public static bool AreFromRepository(string answer) => answer
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Any(line => !line.StartsWith("global\t", StringComparison.Ordinal) && !line.StartsWith("system\t", StringComparison.Ordinal));
}
