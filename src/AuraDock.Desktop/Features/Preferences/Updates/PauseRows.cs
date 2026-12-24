using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Updates;

namespace AuraDock.Desktop.Features.Preferences.Updates;

internal sealed class PauseRows(IUpdatePause pause)
{
    private const int DaysPerWeek = 7;
    private static readonly int[] Weeks = [1, 2, 3, 5];

    public PreferenceRow Create() => new LiveRows("Pausar atualizações", ReadAsync);

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var end = await Task.Run(pause.GetEnd);
        var choices = new List<ChoiceItem> { new("Não pausar", end is null, () => RowActions.ChangeAsync(pause.ResumeAsync, refresh)) };
        choices.AddRange(Weeks.Select(weeks => new ChoiceItem(weeks == 1 ? "1 semana" : $"{weeks} semanas", false, () => RowActions.ChangeAsync(() => pause.PauseAsync(weeks * DaysPerWeek), refresh))));
        var note = end is { } date ? $"Pausadas até {RegionalDisplay.Current.FormatDate(date)}." : "Sem pausa. Correções de segurança também param durante a pausa.";
        return [new ChoiceRow("Pausar atualizações", () => choices, $"{note} Exige administrador.")];
    }
}
