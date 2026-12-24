using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Tests.Computer;

public sealed class ScreenColorSettingsTests
{
    [Theory]
    [InlineData(19, true)]
    [InlineData(0, true)]
    [InlineData(6, true)]
    [InlineData(7, false)]
    [InlineData(18, false)]
    public void TheNightCanCrossMidnight(int hour, bool isNight) =>
        Assert.Equal(isNight, new ScreenColorSettings { Night = NightMode.Scheduled }.IsNight(hour));

    [Theory]
    [InlineData(1, true)]
    [InlineData(5, false)]
    [InlineData(0, false)]
    public void TheNightCanStayInOneDay(int hour, bool isNight) =>
        Assert.Equal(isNight, new ScreenColorSettings { Night = NightMode.Scheduled, StartHour = 1, EndHour = 5 }.IsNight(hour));
}
