using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Tests.Terminal;

public sealed class FolderAddressTests
{
    [Theory]
    [InlineData(@"C:\work\my app")]
    [InlineData("/home/me")]
    [InlineData(@"\\wsl.localhost\Ubuntu\home")]
    [InlineData(@"\\wsl$\Ubuntu")]
    [InlineData("")]
    public void TrustsFoldersOfThisComputer(string folder) => Assert.True(FolderAddress.IsTrusted(folder));

    [Theory]
    [InlineData(@"\\1.2.3.4\share")]
    [InlineData("//1.2.3.4/share")]
    [InlineData(@"\/server\share")]
    [InlineData(@"\\?\UNC\server\share")]
    public void RefusesFoldersOfOtherComputers(string folder) => Assert.False(FolderAddress.IsTrusted(folder));

    [Theory]
    [InlineData("/tmp/\" --exec tool")]
    [InlineData("/tmp/a\nb")]
    public void RefusesCharactersThatChangeACommand(string folder) => Assert.False(FolderAddress.IsTrusted(folder));

    [Fact]
    public void RefusesANetworkFolderInsideAnAddress() => Assert.False(FolderAddress.IsTrusted(FolderAddress.Read("file:////server/share")));

    [Fact]
    public void ReadsTheFolderOfAnAddress() => Assert.Equal("/home/my app", FolderAddress.Read("file://computer/home/my%20app"));
}
