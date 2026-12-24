using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Tests.Terminal;

public sealed class ShellFolderTests
{
    private static readonly TerminalProfile PowerShell = new() { Shell = ShellKind.PowerShell };
    private static readonly TerminalProfile Cmd = new() { Shell = ShellKind.Cmd };
    private static readonly TerminalProfile Ubuntu = new() { Shell = ShellKind.Bash, Distribution = "Ubuntu" };

    [Theory]
    [InlineData(ShellKind.PowerShell, @"C:\my work", @"Set-Location -LiteralPath 'C:\my work'")]
    [InlineData(ShellKind.PowerShell, "C:\\it's; $(calc) `n", "Set-Location -LiteralPath 'C:\\it''s; $(calc) `n'")]
    [InlineData(ShellKind.PowerShell, "C:\\a\u2019; calc", "Set-Location -LiteralPath 'C:\\a\u2019\u2019; calc'")]
    [InlineData(ShellKind.Bash, "/home/it's; $(rm)", @" cd -- '/home/it'\''s; $(rm)'")]
    [InlineData(ShellKind.Cmd, @"C:\a & b", "cd /d \"C:\\a & b\"")]
    public void WritesTheFolderAsASingleText(ShellKind shell, string folder, string expected) => Assert.Equal(expected, ShellFolder.CreateCommand(shell, folder));

    [Theory]
    [InlineData(ShellKind.Bash, "/tmp/a\nrm")]
    [InlineData(ShellKind.PowerShell, "C:\\a\rcalc")]
    [InlineData(ShellKind.Cmd, @"C:\%PATH%")]
    [InlineData(ShellKind.Cmd, "C:\\a\" & calc")]
    [InlineData(ShellKind.Other, @"C:\work")]
    [InlineData(ShellKind.Bash, "")]
    public void RefusesWhatCannotBeWrittenSafely(ShellKind shell, string folder) => Assert.Null(ShellFolder.CreateCommand(shell, folder));

    [Fact]
    public void ALinuxShellOnlyReachesItsOwnFolders()
    {
        Assert.Equal("/home/me", ShellFolder.FromWindows(Ubuntu, @"\\wsl.localhost\Ubuntu\home\me"));
        Assert.Null(ShellFolder.FromWindows(Ubuntu, @"\\wsl.localhost\Debian\home"));
        Assert.Null(ShellFolder.FromWindows(Ubuntu, @"C:\work"));
    }

    [Fact]
    public void TheCommandPromptDoesNotReachTheNetwork()
    {
        Assert.Null(ShellFolder.FromWindows(Cmd, @"\\server\share"));
        Assert.Equal(@"\\server\share", ShellFolder.FromWindows(PowerShell, @"\\server\share"));
    }

    [Fact]
    public void PlacesThatAreNotFoldersAreNotSent() => Assert.Null(ShellFolder.FromWindows(PowerShell, "auradock:computer"));

    [Fact]
    public void ALinuxFolderIsOpenedThroughWindows()
    {
        Assert.Equal(@"\\wsl.localhost\Ubuntu\home\me", ShellFolder.ToWindows(Ubuntu, "/home/me"));
        Assert.Equal(@"C:\work", ShellFolder.ToWindows(PowerShell, @"C:\work"));
    }

    [Fact]
    public void OnlyLinuxTellsUpperFromLowerCase()
    {
        Assert.True(ShellFolder.Same(@"C:\Work\", @"c:\work"));
        Assert.False(ShellFolder.Same("/home/Me", "/home/me"));
    }
}
