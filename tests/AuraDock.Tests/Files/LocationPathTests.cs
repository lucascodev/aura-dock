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
    [InlineData(LocationPath.Recent, null)]
    public void FindsWhereToGoUp(string path, string? parent) => Assert.Equal(parent, LocationPath.GetParent(path));

    [Theory]
    [InlineData(" \"//server/pasta\" ", @"\\server\pasta")]
    [InlineData(@"\\wsl$\Ubuntu", @"\\wsl.localhost\Ubuntu")]
    [InlineData("D:", @"D:\")]
    public void UnderstandsWhatIsTyped(string typed, string path) => Assert.Equal(path, LocationPath.Normalize(typed));

    [Fact]
    public void TheWayBeginsInTheGivenFolder()
    {
        Assert.Equal([@"C:\a", @"C:\a\b", @"C:\a\b\c"], LocationPath.GetTrail(@"c:\A", @"C:\a\b\c"));
        Assert.Equal([LocationPath.Computer, @"C:\"], LocationPath.GetTrail(LocationPath.Computer, @"C:\"));
        Assert.Equal([@"D:\other"], LocationPath.GetTrail(@"C:\a", @"D:\other"));
    }

    [Theory]
    [InlineData(@"E:\", true)]
    [InlineData("e:", true)]
    [InlineData(@"E:\photos", false)]
    [InlineData(@"\\server\share", false)]
    [InlineData(LocationPath.Computer, false)]
    public void KnowsAWholeDrive(string path, bool isDrive) => Assert.Equal(isDrive, LocationPath.IsDrive(path));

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
