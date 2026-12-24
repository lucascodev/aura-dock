using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Overview;

namespace AuraDock.Tests.Windowing;

public sealed class OverviewLayoutTests
{
    private const double Gap = 40;
    private const double LabelHeight = 44;
    private static readonly ScreenRect Area = new(60, 92, 3320, 1180);

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(11)]
    public void WindowsFitWithoutOverlap(int count)
    {
        var windows = Enumerable.Range(0, count).Select(i => new ScreenRect(i * 200, i * 90, 400 + (i * 150), 300 + (i * 80))).ToArray();

        var places = OverviewLayout.Arrange(windows, Area, Gap, LabelHeight);

        Assert.Equal(count, places.Count);
        Assert.All(places, place => Assert.True(place.Left >= Area.Left - 1 && place.Top >= Area.Top - 1 && place.Right <= Area.Right + 1 && place.Bottom + LabelHeight <= Area.Bottom + 1));
        for (var i = 0; i < count; i++) Assert.All(places.Skip(i + 1), other => Assert.False(Overlap(places[i], other)));
    }

    [Fact]
    public void AnEmptyDesktopHasNoPlaces() => Assert.Empty(OverviewLayout.Arrange([], Area, Gap, LabelHeight));

    private static bool Overlap(ScreenRect first, ScreenRect second) =>
        first.Left < second.Right && second.Left < first.Right && first.Top < second.Bottom && second.Top < first.Bottom;
}
