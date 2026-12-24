using AuraDock.Domain.Calendars;

namespace AuraDock.Tests.Calendars;

public sealed class CalendarMonthTests
{
    [Fact]
    public void FillsWholeWeeksFromSunday()
    {
        var days = CalendarMonth.GetDays(new DateOnly(2026, 12, 23));

        Assert.Equal(35, days.Count);
        Assert.Equal(new DateOnly(2026, 11, 29), days[0].Date);
        Assert.Equal(new DateOnly(2027, 1, 2), days[^1].Date);
        Assert.Equal(31, days.Count(day => day.IsInMonth));
    }

    [Fact]
    public void CanStartOnMonday()
    {
        var days = CalendarMonth.GetDays(new DateOnly(2026, 12, 23), DayOfWeek.Monday);

        Assert.Equal(new DateOnly(2026, 11, 30), days[0].Date);
        Assert.Equal(0, days.Count % 7);
    }
}
