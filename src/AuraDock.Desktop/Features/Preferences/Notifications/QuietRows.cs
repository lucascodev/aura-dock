using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Desktop.Features.Preferences.Notifications;

internal sealed class QuietRows(DoNotDisturb quiet, Action<string> openWindowsPage)
{
    private const int MorningHour = 8;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Do Not Disturb")),
        new LiveRows(T("Do Not Disturb"), ReadAsync),
        SwitchRow.Create(T("Turn on at a set time"), () => quiet.Settings.HasSchedule, value => quiet.EditSchedule(settings => settings with { HasSchedule = value }), T("If you change it by hand during that time, your choice stands until the next one.")),
        new SliderRow(T("Do Not Disturb starts at"), 0, 23, " h", () => quiet.Settings.StartHour, value => quiet.EditSchedule(settings => settings with { StartHour = (int)value })),
        new SliderRow(T("Do Not Disturb ends at"), 0, 23, " h", () => quiet.Settings.EndHour, value => quiet.EditSchedule(settings => settings with { EndHour = (int)value })),
        new HeadingRow(T("Notices"))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        await Task.Run(quiet.Update);
        if (!quiet.IsAvailable)
        {
            return [new ActionRow(T("Do Not Disturb"), "Windows ↗", () =>
            {
                openWindowsPage("quiethours");
                return Task.CompletedTask;
            }, T("This version of Windows did not answer Aura Dock."))];
        }
        var state = !quiet.IsOn ? T("The notices appear on the screen.") : quiet.Settings.Until is { } end ? T($"On until {RegionalDisplay.Current.FormatMoment(end)}. The notifications go only to the panel.") : T("On. The notifications go only to the panel.");
        return
        [
            new ChoiceRow(T("Do Not Disturb"), () =>
            [
                CreateChoice(T("Off"), !quiet.IsOn, quiet.TurnOff, refresh),
                CreateChoice(T("On"), quiet.IsOn && quiet.Settings.Until is null, () => quiet.TurnOn(), refresh),
                CreateChoice(T("For 1 hour"), false, () => quiet.TurnOn(DateTime.Now.AddHours(1)), refresh),
                CreateChoice(T("For 4 hours"), false, () => quiet.TurnOn(DateTime.Now.AddHours(4)), refresh),
                CreateChoice(T($"Until tomorrow at {MorningHour}:00"), false, () => quiet.TurnOn(DateTime.Today.AddDays(1).AddHours(MorningHour)), refresh)
            ], state)
        ];
    }

    private static ChoiceItem CreateChoice(string text, bool isSelected, Action change, Action refresh) => new(text, isSelected, async () =>
    {
        await Task.Run(change);
        refresh();
    });
}
