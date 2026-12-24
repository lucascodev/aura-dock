using AuraDock.Domain.Windowing;
using AuraDock.Domain.Windowing.Motion;

namespace AuraDock.Tests.Windowing;

public sealed class MinimizeMotionTests
{
    private static readonly ScreenRect Window = new(400, 100, 1200, 800);
    private static readonly ScreenRect Icon = MinimizeMotion.FitInside(new ScreenRect(1700, 1370, 50, 50), Window);

    [Fact]
    public void BeginsWithTheWholeWindow() => Assert.All(MinimizeMotion.GetGenieRows(Window, Icon, 0), row =>
    {
        Assert.Equal(Window.Left, row.Left, 6);
        Assert.Equal(Window.Right, row.Right, 6);
    });

    [Fact]
    public void EndsInsideTheIcon() => Assert.All(MinimizeMotion.GetGenieRows(Window, Icon, 1), row =>
    {
        Assert.Equal(Icon.Left, row.Left, 6);
        Assert.Equal(Icon.Right, row.Right, 6);
    });

    [Fact]
    public void IsNarrowerNearTheIcon()
    {
        var rows = MinimizeMotion.GetGenieRows(Window, Icon, 0.5);

        Assert.True(rows[^1].Right - rows[^1].Left < rows[0].Right - rows[0].Left);
    }
}
