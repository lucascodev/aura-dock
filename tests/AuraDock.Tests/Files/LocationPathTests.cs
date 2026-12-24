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

    [Fact]
    public void FilesGoIntoAShareButNotIntoAServer()
    {
        Assert.True(LocationPath.AcceptsFiles(@"\\server\share"));
        Assert.False(LocationPath.AcceptsFiles(@"\\server"));
    }
}
