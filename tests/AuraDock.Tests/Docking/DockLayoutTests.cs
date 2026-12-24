using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming.Docking;

namespace AuraDock.Tests.Docking;

public sealed class DockLayoutTests
{
    private static readonly DockTheme Theme = new();

    [Fact]
    public void ASeparatorTakesRoomButHasNoCenter()
    {
        var app = new DockEntry(DockEntryKind.App);

        var centers = DockLayout.GetRestingCenters([app, app, new DockEntry(DockEntryKind.Separator), app], Theme);

        Assert.Equal(3, centers.Count);
        Assert.Equal(58, centers[1] - centers[0], 6);
        Assert.Equal(75, centers[2] - centers[1], 6);
    }

    [Fact]
    public void ThePanelStartsAtTheLeft()
    {
        var app = new DockEntry(DockEntryKind.App);

        var centers = DockLayout.GetPanelCenters([app, app], Theme, 1000, 10);

        Assert.Equal(-461, centers[0], 6);
        Assert.Equal(-403, centers[1], 6);
    }

    [Theory]
    [InlineData(0, 84)]
    [InlineData(75, 67)]
    [InlineData(150, 50)]
    public void IconsGrowNearThePointer(double distance, double size) => Assert.Equal(size, Magnifier.GetSize(distance, Theme), 6);
}
