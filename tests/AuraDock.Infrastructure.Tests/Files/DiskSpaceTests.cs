using AuraDock.Infrastructure.Files.Details;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class DiskSpaceTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly DiskSpace disk = new();

    [Fact]
    public async Task TellsTheFreeSpaceOfTheDiskOfAFolder()
    {
        if (!OperatingSystem.IsWindows()) return;

        var free = await disk.GetFreeAsync(files.CreateFolder("photos"));

        Assert.True(free > 0);
    }

    [Fact]
    public async Task TellsNothingAboutAFolderThatIsNotThere()
    {
        if (!OperatingSystem.IsWindows()) return;

        Assert.Null(await disk.GetFreeAsync(files.GetPath("missing")));
    }

    public void Dispose() => files.Dispose();
}
