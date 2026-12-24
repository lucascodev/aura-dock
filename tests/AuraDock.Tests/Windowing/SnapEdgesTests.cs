using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Snapping;

namespace AuraDock.Tests.Windowing;

public sealed class SnapEdgesTests
{
    private static readonly ScreenRect Area = new(0, 28, 3440, 1330);

    [Fact]
    public void TheSideTakesHalf() => Assert.Equal(new ScreenRect(0, 0, 0.5, 1), SnapEdges.Find(0, 700, Area));

    [Fact]
    public void TheCornerTakesAQuarter() => Assert.Equal(new ScreenRect(0.5, 0.5, 0.5, 0.5), SnapEdges.Find(3439, 1350, Area));

    [Fact]
    public void TheTopTakesEverything() => Assert.Equal(new ScreenRect(0, 0, 1, 1), SnapEdges.Find(1700, 0, Area));

    [Fact]
    public void TheMiddleTakesNothing() => Assert.Null(SnapEdges.Find(1700, 700, Area));
}
