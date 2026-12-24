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
    private static readonly (string Text, DayOfWeek Day)[] Days = [("Domingo", DayOfWeek.Sunday), ("Segunda-feira", DayOfWeek.Monday), ("Sábado", DayOfWeek.Saturday)];
    private static readonly (string Text, NumberFormat Format)[] Numbers = [("1.234,56", new NumberFormat(",", ".")), ("1,234.56", new NumberFormat(".", ","))];

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new ViewRow("Como fica a data e a hora", () => new RegionPreview()),
        new LiveRows("Fuso horário", ReadTimeZoneAsync),
        new HeadingRow("Formatos"),
        new ChoiceRow("Data curta", () => CreateDates()),
        new ChoiceRow("Relógio", () => [CreateClock("24 horas", true), CreateClock("12 horas, com AM e PM", false)]),
        new ChoiceRow("Primeiro dia da semana", () => Days.Select(option => new ChoiceItem(option.Text, option.Day == region.FirstDay, () => Task.Run(() => region.FirstDay = option.Day))).ToList()),
        new ChoiceRow("Números", () => Numbers.Select(option => new ChoiceItem(option.Text, option.Format == region.Numbers, () => Task.Run(() => region.Numbers = option.Format))).ToList(), "Vale para os apps que seguem o Windows. Os abertos podem precisar reabrir.")
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadTimeZoneAsync(Action refresh)
    {
        var current = await Task.Run(() => region.TimeZone);
        return [new ActionRow("Fuso horário", "Alterar", () => ChangeTimeZoneAsync(current, refresh), current.Name)];
    }

    private async Task ChangeTimeZoneAsync(TimeZoneChoice current, Action refresh)
    {
        var zones = await Task.Run(region.GetTimeZones);
        var picker = new ListPickerWindow("Fuso horário", zones.Select(zone => zone.Name).Distinct().ToList(), current.Name, theme) { Owner = owner };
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
