using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Infrastructure.Terminal;

// This runs by itself in every folder that the terminal enters, and the settings of a repository can name programs for git to run.
// So a repository received from someone else must not be able to run anything here.
public sealed class GitStatusReader : IGitStatusReader
{
    private const int NothingFound = 1;

    public async Task<GitStatus?> ReadAsync(string folder, string distribution)
    {
        if (folder.Length == 0 || (distribution.Length == 0 && !Directory.Exists(folder))) return null;
        return await HasOwnProgramsAsync(folder, distribution)
            ? await ReadBranchAsync(folder, distribution)
            : await ReadEverythingAsync(folder, distribution);
    }

    // Reading the settings runs nothing. When git cannot answer, the repository is not trusted.
    private static async Task<bool> HasOwnProgramsAsync(string folder, string distribution)
    {
        var result = await GitProgram.RunAsync(folder, distribution, "config", "--show-scope", "--includes", "--get-regexp", @"^filter\..*\.(clean|process)$");
        return result is not { } answer || (answer.Code != NothingFound && (answer.Code != 0 || GitFilters.AreFromRepository(answer.Output)));
    }

    // Without the locks option, reading the state could get in the way of a git command of the person.
    private static async Task<GitStatus?> ReadEverythingAsync(string folder, string distribution)
    {
        var result = await GitProgram.RunAsync(folder, distribution, "--no-optional-locks", "-c", "core.fsmonitor=", "status", "--porcelain=v2", "--branch", "--ignore-submodules=all");
        return result is (0, var output) ? GitStatus.Parse(output) : null;
    }

    private static async Task<GitStatus?> ReadBranchAsync(string folder, string distribution)
    {
        var result = await GitProgram.RunAsync(folder, distribution, "symbolic-ref", "--quiet", "--short", "HEAD");
        return result is (0, var output) && output.Trim() is { Length: > 0 } branch ? new GitStatus(branch, 0, 0, 0) : null;
    }
}
