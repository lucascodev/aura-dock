using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Computer.Display;

namespace AuraDock.Tests.Computer;

public sealed class MonitorArrangementTests
{
    private static readonly DisplayMonitor[] Monitors =
    [
        new("A", "A", new ScreenRect(0, 0, 3440, 1440), true),
        new("B", "B", new ScreenRect(3440, 200, 1920, 1080), false)
    ];

    // Windows requires the main monitor to begin at zero.
    [Fact]
    public void MovesEverythingAroundTheNewMainMonitor()
    {
        var arranged = MonitorArrangement.MakePrimary(Monitors, "B");

        Assert.True(arranged[1].IsPrimary);
        Assert.False(arranged[0].IsPrimary);
        Assert.Equal((0d, 0d), (arranged[1].Bounds.Left, arranged[1].Bounds.Top));
        Assert.Equal((-3440d, -200d), (arranged[0].Bounds.Left, arranged[0].Bounds.Top));
    }

    [Fact]
    public void PlacesAMonitorOnEverySide() => Assert.All(Enum.GetValues<MonitorSide>(), side =>
    {
        var arranged = MonitorArrangement.Move(Monitors, "B", side);
        Assert.Equal(side, MonitorArrangement.FindSide(arranged[1].Bounds, arranged[0].Bounds));
    });
}
