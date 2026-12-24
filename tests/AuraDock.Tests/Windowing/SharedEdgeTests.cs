using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Snapping;

namespace AuraDock.Tests.Windowing;

public sealed class SharedEdgeTests
{
    private static readonly WindowTile Left = new(1, new ScreenRect(0, 0, 1000, 900));
    private static readonly WindowTile Right = new(2, new ScreenRect(1000, 0, 1000, 900));

    [Fact]
    public void BothWindowsFollowTheEdge() => Assert.Equal("1: 0-1200, 2: 1200-2000", Move([Left, Right], 1, EdgeSide.Right, 200));

    [Fact]
    public void AWholeColumnFollowsTheEdge()
    {
        WindowTile[] tiles = [Left, new(2, new ScreenRect(1000, 0, 1000, 450)), new(3, new ScreenRect(1000, 450, 1000, 450))];

        Assert.Equal("1: 0-1100, 2: 1100-2000, 3: 1100-2000", Move(tiles, 2, EdgeSide.Left, 100));
    }

    [Fact]
    public void AnEdgeWithoutNeighborsIsNotShared() => Assert.Null(SharedEdge.Find([Left, Right], 1, EdgeSide.Left, 0));

    private static string Move(WindowTile[] tiles, nint window, EdgeSide side, double distance) =>
        string.Join(", ", SharedEdge.Find(tiles, window, side, 0)!.Move(distance).OrderBy(tile => tile.Handle).Select(tile => $"{tile.Handle}: {tile.Bounds.Left}-{tile.Bounds.Right}"));
}
