using AuraDock.Domain.DesktopArea.Grid;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.DesktopArea;

namespace AuraDock.Tests.DesktopArea;

public sealed class DesktopGridTests
{
    private static readonly DesktopGrid Grid = new(1000, 500, 100, 100, DesktopSide.Right);

    [Fact]
    public void CountsFromTheChosenSide() => Assert.Equal((900d, 100d), Grid.GetPosition(new GridCell(0, 1)));

    [Fact]
    public void KeepsWhatIsDroppedOutsideInTheLastCell() => Assert.Equal(new GridCell(9, 4), Grid.FindCell(-500, 9999));

    [Fact]
    public void ReturnsSavedPlacesAndFillsTheRest()
    {
        var saved = new Dictionary<string, GridCell> { ["b"] = new(0, 0), ["z"] = new(50, 0) };

        var places = DesktopLayout.Restore(Grid, ["a", "b", "z"], saved);

        Assert.Equal(new GridCell(0, 0), places["b"]);
        Assert.Equal(new GridCell(0, 1), places["a"]);
        Assert.Equal(new GridCell(0, 2), places["z"]);
    }
}
