using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Desktop.Features.Preferences.Display;

internal sealed class NightRows(ScreenColorControl colors)
{
    private static readonly (string Text, NightMode Mode)[] NightModes = [(T("Off", "feminine"), NightMode.Off), (T("On", "feminine"), NightMode.On), (T("On schedule"), NightMode.Scheduled)];

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Night light")),
        new ChoiceRow(T("Night light"), () => NightModes.Select(option => new ChoiceItem(option.Text, option.Mode == colors.Settings.Night, () => EditAsync(settings => settings with { Night = option.Mode }))).ToList(), T("Made by Aura Dock. Leave the Windows one off so that they do not add up.")),
        new SliderRow(T("Strength"), 5, 100, "%", () => colors.Settings.Warmth, value => colors.Edit(settings => settings with { Warmth = (int)value })),
        new SliderRow(T("Starts at"), 0, 23, " h", () => colors.Settings.StartHour, value => colors.Edit(settings => settings with { StartHour = (int)value }), T("Used by the option On schedule.")),
        new SliderRow(T("Ends at"), 0, 23, " h", () => colors.Settings.EndHour, value => colors.Edit(settings => settings with { EndHour = (int)value }))
    ];

    private Task EditAsync(Func<ScreenColorSettings, ScreenColorSettings> change) => Task.Run(() => colors.Edit(change));
}
