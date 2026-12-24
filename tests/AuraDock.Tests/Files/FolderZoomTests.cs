using AuraDock.Domain.Files;

namespace AuraDock.Tests.Files;

public sealed class FolderZoomTests
{
    [Fact]
    public void GoesUpAndDownByTheSameSteps()
    {
        var closer = FolderZoom.GetNext(FolderZoom.Normal);

        Assert.True(closer > FolderZoom.Normal);
        Assert.Equal(FolderZoom.Normal, FolderZoom.GetPrevious(closer));
    }

    [Fact]
    public void StopsAtTheEnds()
    {
        Assert.Equal(FolderZoom.Largest, FolderZoom.GetNext(FolderZoom.Largest));
        Assert.Equal(FolderZoom.Smallest, FolderZoom.GetPrevious(FolderZoom.Smallest));
    }

    [Theory]
    [InlineData(72, 1, 72)]
    [InlineData(72, 1.5, 108)]
    [InlineData(32, 0.5, 24)]
    [InlineData(160, 3, 256)]
    // The images of the list view are already this small.
    [InlineData(20, 0.5, 20)]
    public void TheIconsKeepASizeThatCanBeSeen(double normal, double zoom, double expected) => Assert.Equal(expected, FolderZoom.GetIconSize(normal, zoom));
}
