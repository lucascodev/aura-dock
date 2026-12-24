using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Updates;

namespace AuraDock.Desktop.Features.Preferences.Updates;

internal sealed class UpdateRows(ISystemUpdates updates, Action<string> openWindowsPage)
{
    private IReadOnlyList<string>? pending;
    private Task<IReadOnlyList<string>>? search;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new LiveRows("Procurar atualizações pendentes", ReadPendingAsync),
        new HeadingRow("Instaladas por último"),
        new LiveRows("Histórico de atualizações", ReadRecentAsync, "", "Lendo histórico…")
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadPendingAsync(Action refresh)
    {
        var rows = new List<PreferenceRow>();
        if (await Task.Run(() => updates.NeedsRestart)) rows.Add(new InformationRow("Reinício pendente", "Reinicie o PC para terminar de instalar"));
        rows.Add(new ActionRow("Procurar atualizações", "Procurar", () => SearchAsync(refresh), "Pode levar um minuto."));
        if (pending is null) return rows;
        if (pending.Count == 0)
        {
            rows.Add(new InformationRow("Tudo em dia", ""));
            return rows;
        }
        rows.AddRange(pending.Select(title => new ActionRow(title, "Instalar ↗", () =>
        {
            openWindowsPage("windowsupdate");
            return Task.CompletedTask;
        }, "A instalação exige administrador e é feita pelo Windows.")));
        return rows;
    }

    // Leaving the page and asking again waits for the same search.
    private async Task SearchAsync(Action refresh)
    {
        search ??= Task.Run(updates.FindPending);
        try
        {
            pending = await search;
        }
        finally
        {
            search = null;
        }
        refresh();
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadRecentAsync(Action refresh)
    {
        var recent = await Task.Run(updates.GetRecent);
        return recent.Count == 0
            ? [new InformationRow("Nenhuma registrada", "")]
            : recent.Select(update => (PreferenceRow)new InformationRow(update.Title, update.IsInstalled ? RegionalDisplay.Current.FormatDate(update.Date) : $"{RegionalDisplay.Current.FormatDate(update.Date)}, falhou")).ToList();
    }
}
