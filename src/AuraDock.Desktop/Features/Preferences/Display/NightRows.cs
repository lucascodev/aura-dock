using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Desktop.Features.Preferences.Display;

internal sealed class NightRows(ScreenColorControl colors)
{
    private static readonly (string Text, NightMode Mode)[] NightModes = [("Desligada", NightMode.Off), ("Ligada", NightMode.On), ("No horário", NightMode.Scheduled)];

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Luz noturna"),
        new ChoiceRow("Luz noturna", () => NightModes.Select(option => new ChoiceItem(option.Text, option.Mode == colors.Settings.Night, () => EditAsync(settings => settings with { Night = option.Mode }))).ToList(), "Feita pelo Aura Dock. Deixe a do Windows desligada para não somar as duas."),
        new SliderRow("Intensidade", 5, 100, "%", () => colors.Settings.Warmth, value => colors.Edit(settings => settings with { Warmth = (int)value })),
        new SliderRow("Começa às", 0, 23, " h", () => colors.Settings.StartHour, value => colors.Edit(settings => settings with { StartHour = (int)value }), "Usado na opção No horário."),
        new SliderRow("Termina às", 0, 23, " h", () => colors.Settings.EndHour, value => colors.Edit(settings => settings with { EndHour = (int)value }))
    ];

    private Task EditAsync(Func<ScreenColorSettings, ScreenColorSettings> change) => Task.Run(() => colors.Edit(change));
}
