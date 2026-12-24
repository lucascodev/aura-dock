using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Tests.Terminal;

public sealed class GitFiltersTests
{
    [Theory]
    [InlineData("")]
    [InlineData("system\tfilter.lfs.clean git-lfs\nglobal\tfilter.lfs.process git-lfs\n")]
    public void TrustsWhatThePersonConfigured(string answer) => Assert.False(GitFilters.AreFromRepository(answer));

    [Theory]
    [InlineData("system\tfilter.lfs.clean git-lfs\nlocal\tfilter.x.clean tool\n")]
    [InlineData("worktree\tfilter.x.clean tool")]
    [InlineData("something new\tfilter.x.clean tool")]
    public void DoesNotTrustTheRepository(string answer) => Assert.True(GitFilters.AreFromRepository(answer));
}
