using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Updates;

namespace AuraDock.Desktop.Features.Preferences.Updates;

internal sealed class PauseRows(IUpdatePause pause)
{
    private const int DaysPerWeek = 7;
    private static readonly int[] Weeks = [1, 2, 3, 5];

    public PreferenceRow Create() => new LiveRows(T("Pause updates"), ReadAsync);

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var end = await Task.Run(pause.GetEnd);
        var choices = new List<ChoiceItem> { new(T("Do not pause"), end is null, () => RowActions.ChangeAsync(pause.ResumeAsync, refresh)) };
        choices.AddRange(Weeks.Select(weeks => new ChoiceItem(weeks == 1 ? T("1 week") : T($"{weeks} weeks"), false, () => RowActions.ChangeAsync(() => pause.PauseAsync(weeks * DaysPerWeek), refresh))));
        var note = end is { } date ? T($"Paused until {RegionalDisplay.Current.FormatDate(date)}.") : T("Not paused. Security fixes also stop during a pause.");
        return [new ChoiceRow(T("Pause updates"), () => choices, T($"{note} Requires administrator."))];
    }
}
