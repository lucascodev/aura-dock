using System.Windows.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Panels.Calendar;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class CalendarWidget : Border, IDesktopWidget
{
    private readonly CalendarView calendar;
    private DateTime shownDay = DateTime.Today;

    public CalendarWidget(ShellTheme theme, PopupBrushes brushes)
    {
        calendar = new CalendarView(theme, brushes);
        Child = calendar;
    }

    public Task UpdateAsync()
    {
        if (shownDay == DateTime.Today) return Task.CompletedTask;
        shownDay = DateTime.Today;
        calendar.ShowToday();
        return Task.CompletedTask;
    }
}
