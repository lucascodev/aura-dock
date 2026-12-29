using AuraDock.Domain.Files.Drives;
using AuraDock.Infrastructure.Files.Drives;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class DriveToolsTests
{
    private readonly DriveTools drives = new();

    [Fact]
    public void DoesNotOfferToFormatTheDriveOfWindows()
    {
        if (!OperatingSystem.IsWindows()) return;

        var options = drives.GetOptions(Path.GetPathRoot(Environment.SystemDirectory)!);

        Assert.True(options.CanRename);
        Assert.False(options.CanFormat);
    }

    [Fact]
    public void AFolderHasNoOptionsOfADrive()
    {
        if (!OperatingSystem.IsWindows()) return;

        Assert.Equal(DriveOptions.None, drives.GetOptions(Environment.SystemDirectory));
        Assert.Equal(DriveOptions.None, drives.GetOptions(@"\\server\share"));
    }
}
