using AuraDock.UseCases.Windowing.Overview;

namespace AuraDock.Tests.Windowing;

public sealed class WindowCycleTests
{
    private readonly FakeWindows windows = new();

    public WindowCycleTests()
    {
        foreach (var handle in new nint[] { 3, 1, 2 }) windows.Add(handle, "editor");
    }

    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(3, 1, 1)]
    [InlineData(1, -1, 3)]
    public void TheWheelGoesThroughTheWindowsBothWays(int active, int direction, int expected) =>
        Assert.Equal((nint)expected, WindowCycle.GetNeighbor(windows.GetOpenWindows(), active, direction).Handle);

    [Fact]
    public void StartsAtTheOneInFront() => Assert.Equal((nint)3, WindowCycle.GetNeighbor(windows.GetOpenWindows(), 9, 1).Handle);
}
