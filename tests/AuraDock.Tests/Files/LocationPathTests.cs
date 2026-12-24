using AuraDock.Domain.Files.Places;

namespace AuraDock.Tests.Files;

public sealed class LocationPathTests
{
    [Theory]
    [InlineData(@"C:\a", @"C:\")]
    [InlineData(@"C:\a\b\", @"C:\a")]
    [InlineData(@"\\server\share", @"\\server")]
    [InlineData(@"\\wsl.localhost\Ubuntu", @"\\wsl.localhost")]
    [InlineData(@"C:\", LocationPath.Computer)]
    [InlineData(@"\\server", LocationPath.Network)]
    [InlineData(LocationPath.Computer, null)]
    public void FindsWhereToGoUp(string path, string? parent) => Assert.Equal(parent, LocationPath.GetParent(path));

    [Theory]
    [InlineData(" \"//server/pasta\" ", @"\\server\pasta")]
    [InlineData(@"\\wsl$\Ubuntu", @"\\wsl.localhost\Ubuntu")]
    [InlineData("D:", @"D:\")]
    public void UnderstandsWhatIsTyped(string typed, string path) => Assert.Equal(path, LocationPath.Normalize(typed));

    [Fact]
    public void ConvertsFoldersOfLinux() => Assert.Equal(("Ubuntu", "/home/me"), LocationPath.ToLinux(@"\\wsl.localhost\Ubuntu\home\me"));

    [Theory]
    [InlineData(@"C:\a", @"C:\", true)]
    [InlineData(@"C:\A\b", @"C:\a", true)]
    [InlineData(@"C:\a", @"C:\a\", true)]
    [InlineData(@"C:\ab", @"C:\a", false)]
    public void KnowsWhatIsInsideAFolder(string path, string folder, bool isInside) => Assert.Equal(isInside, LocationPath.IsInside(path, folder));

    [Fact]
    public void FilesGoIntoAShareButNotIntoAServer()
    {
        Assert.True(LocationPath.AcceptsFiles(@"\\server\share"));
        Assert.False(LocationPath.AcceptsFiles(@"\\server"));
    }
}
