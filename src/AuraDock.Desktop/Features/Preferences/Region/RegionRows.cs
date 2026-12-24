using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Region;

namespace AuraDock.Desktop.Features.Preferences.Region;

// Time zone and formats.
internal sealed class RegionRows(IRegionalFormats region, ShellTheme theme, Window owner)
{
    private static readonly string[] Dates = ["dd/MM/yyyy", "dd/MM/yy", "yyyy-MM-dd", "MM/dd/yyyy"];
    private static readonly (string Text, DayOfWeek Day)[] Days = [(T("Sunday"), DayOfWeek.Sunday), (T("Monday"), DayOfWeek.Monday), (T("Saturday"), DayOfWeek.Saturday)];
    private static readonly (string Text, NumberFormat Format)[] Numbers = [("1.234,56", new NumberFormat(",", ".")), ("1,234.56", new NumberFormat(".", ","))];

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new ViewRow(T("How the date and time look"), () => new RegionPreview()),
        new LiveRows(T("Time zone"), ReadTimeZoneAsync),
        new HeadingRow(T("Formats")),
        new ChoiceRow(T("Short date"), () => CreateDates()),
        new ChoiceRow(T("Clock"), () => [CreateClock(T("24 hours"), true), CreateClock(T("12 hours, with AM and PM"), false)]),
        new ChoiceRow(T("First day of the week"), () => Days.Select(option => new ChoiceItem(option.Text, option.Day == region.FirstDay, () => Task.Run(() => region.FirstDay = option.Day))).ToList()),
        new ChoiceRow(T("Numbers"), () => Numbers.Select(option => new ChoiceItem(option.Text, option.Format == region.Numbers, () => Task.Run(() => region.Numbers = option.Format))).ToList(), T("Applies to the apps that follow Windows. The open ones may have to be reopened."))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadTimeZoneAsync(Action refresh)
    {
        var current = await Task.Run(() => region.TimeZone);
        return [new ActionRow(T("Time zone"), T("Change"), () => ChangeTimeZoneAsync(current, refresh), current.Name)];
    }

    private async Task ChangeTimeZoneAsync(TimeZoneChoice current, Action refresh)
    {
        var zones = await Task.Run(region.GetTimeZones);
        var picker = new ListPickerWindow(T("Time zone"), zones.Select(zone => zone.Name).Distinct().ToList(), current.Name, theme) { Owner = owner };
        if (picker.ShowDialog() != true || picker.Value == current.Name) return;
        await region.SetTimeZoneAsync(zones.First(zone => zone.Name == picker.Value).Id);
        refresh();
    }

    private List<ChoiceItem> CreateDates()
    {
        var current = region.ShortDate;
        return Dates.Append(current).Distinct().Select(format => new ChoiceItem(
            DateTime.Today.ToString(format, System.Globalization.CultureInfo.InvariantCulture),
            format == current,
            () => Task.Run(() => region.ShortDate = format))).ToList();
    }

    private ChoiceItem CreateClock(string text, bool uses24Hours) => new(text, region.Uses24Hours == uses24Hours, () => Task.Run(() => region.Uses24Hours = uses24Hours));
}
