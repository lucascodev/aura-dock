using AuraDock.Domain.Windowing;

namespace AuraDock.Tests.Windowing;

public class ScreenMeasuresTests
{
    private static readonly ScreenRect Screen = new(0, 0, 3440, 1440);
    private static readonly ScreenRect FreeArea = new(0, 56, 3440, 1228);

    [Theory]
    [InlineData(1, 3440, 1440)]
    [InlineData(1.25, 2752, 1152)]
    [InlineData(2, 1720, 720)]
    public void ALargerScaleLeavesFewerUnits(double scale, double width, double height) =>
        Assert.Equal(new ScreenRect(0, 0, width, height), new ScreenMeasures(Screen, FreeArea, scale).BoundsInUnits);

    [Fact]
    public void TheFreeAreaKeepsItsPlaceOnTheScreen() =>
        Assert.Equal(new ScreenRect(0, 28, 1720, 614), new ScreenMeasures(Screen, FreeArea, 2).FreeAreaInUnits);

    [Fact]
    public void AnotherScaleIsAnotherScreen() =>
        Assert.False(new ScreenMeasures(Screen, FreeArea, 2).IsSameScreen(new ScreenMeasures(Screen, FreeArea, 1)));

    [Fact]
    public void AnotherResolutionIsAnotherScreen() =>
        Assert.False(new ScreenMeasures(Screen, FreeArea, 1).IsSameScreen(new ScreenMeasures(new ScreenRect(0, 0, 1920, 1080), FreeArea, 1)));

    [Fact]
    public void ReservingSpaceKeepsTheSameScreen() =>
        Assert.True(new ScreenMeasures(Screen, FreeArea, 1).IsSameScreen(new ScreenMeasures(Screen, Screen, 1)));
}
