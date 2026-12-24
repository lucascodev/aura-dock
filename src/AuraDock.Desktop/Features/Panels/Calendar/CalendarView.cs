using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Domain.Calendars;
using AuraDock.Domain.Common.Languages;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Desktop.Features.Panels.Calendar;

internal sealed class CalendarView : StackPanel
{
    private const double DaySize = 32;

    private readonly PopupBrushes brushes;
    private readonly DayMarker marker;
    private readonly TextBlock title = new() { FontWeight = FontWeights.Bold, FontSize = 16, VerticalAlignment = VerticalAlignment.Center };
    private readonly UniformGrid grid = new() { Columns = 7, Margin = new Thickness(0, 10, 0, 0) };
    private DateOnly month = DateOnly.FromDateTime(DateTime.Today);

    public CalendarView(ShellTheme theme, PopupBrushes brushes)
    {
        this.brushes = brushes;
        marker = theme.Panels.Today;
        Children.Add(CreateHeader());
        Children.Add(grid);
        Loaded += (_, _) =>
        {
            RegionalDisplay.Changed += Render;
            Render();
        };
        Unloaded += (_, _) => RegionalDisplay.Changed -= Render;
        Render();
    }

    public void ShowToday()
    {
        month = DateOnly.FromDateTime(DateTime.Today);
        Render();
    }

    private DockPanel CreateHeader()
    {
        var header = new DockPanel();
        var next = PanelButton.Create("›", brushes, () => Move(1));
        var previous = PanelButton.Create("‹", brushes, () => Move(-1));
        previous.Margin = new Thickness(0, 0, 6, 0);
        DockPanel.SetDock(next, System.Windows.Controls.Dock.Right);
        DockPanel.SetDock(previous, System.Windows.Controls.Dock.Right);
        header.Children.Add(next);
        header.Children.Add(previous);
        header.Children.Add(title);
        return header;
    }

    private void Move(int months)
    {
        month = month.AddMonths(months);
        Render();
    }

    private void Render()
    {
        title.Text = month.ToString(T("MMMM yyyy"), Translator.Culture);
        grid.Children.Clear();
        var firstDay = RegionalDisplay.Current.FirstDay;
        var names = Translator.Culture.DateTimeFormat.AbbreviatedDayNames;
        for (var index = 0; index < names.Length; index++)
        {
            var name = names[((int)firstDay + index) % names.Length];
            grid.Children.Add(CreateCell(name[..1].ToUpper(Translator.Culture), FontWeights.Bold));
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        foreach (var day in CalendarMonth.GetDays(month, firstDay))
        {
            var isToday = day.Date == today;
            var cell = CreateCell(day.Date.Day.ToString(Translator.Culture), isToday ? FontWeights.Bold : FontWeights.Normal);
            cell.Opacity = day.IsInMonth ? 1 : 0.4;
            if (isToday) cell.Background = brushes.Accent;
            grid.Children.Add(cell);
        }
    }

    private Border CreateCell(string text, FontWeight weight) => new()
    {
        Width = DaySize,
        Height = DaySize,
        Margin = new Thickness(0, 2, 0, 2),
        CornerRadius = new CornerRadius(marker == DayMarker.Circle ? DaySize / 2 : 7),
        Background = Brushes.Transparent,
        Child = new TextBlock
        {
            Text = text,
            FontWeight = weight,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        }
    };
}
