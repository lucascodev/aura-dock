using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Tests.Terminal;

public sealed class GitStatusTests
{
    [Fact]
    public void ReadsBranchAndChanges()
    {
        var status = GitStatus.Parse("# branch.oid 8c0e409a\n# branch.head main\n# branch.ab +2 -1\n1 .M N... a.txt\n? b.txt\n");

        Assert.Equal(new GitStatus("main", 2, 2, 1), status);
    }

    [Fact]
    public void ShowsTheCommitWhenThereIsNoBranch() => Assert.Equal("8c0e409", GitStatus.Parse("# branch.oid 8c0e409a6939\n# branch.head (detached)\n")?.Branch);

    [Fact]
    public void AnswersNothingOutsideARepository() => Assert.Null(GitStatus.Parse(""));
}
