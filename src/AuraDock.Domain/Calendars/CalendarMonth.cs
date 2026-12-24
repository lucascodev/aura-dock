namespace AuraDock.Domain.Calendars;

public static class CalendarMonth
{
    private const int DaysPerWeek = 7;

    public static IReadOnlyList<CalendarDay> GetDays(DateOnly month, DayOfWeek firstDay = DayOfWeek.Sunday)
    {
        var first = new DateOnly(month.Year, month.Month, 1);
        var leading = ((int)first.DayOfWeek - (int)firstDay + DaysPerWeek) % DaysPerWeek;
        var weeks = (int)Math.Ceiling((leading + DateTime.DaysInMonth(month.Year, month.Month)) / (double)DaysPerWeek);

        return Enumerable.Range(-leading, weeks * DaysPerWeek)
            .Select(offset => first.AddDays(offset))
            .Select(date => new CalendarDay(date, date.Month == month.Month))
            .ToList();
    }
}
