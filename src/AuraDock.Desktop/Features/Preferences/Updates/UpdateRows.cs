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
        new LiveRows(T("Look for pending updates"), ReadPendingAsync),
        new HeadingRow(T("Last installed")),
        new LiveRows(T("Update history"), ReadRecentAsync, "", T("Reading history…"))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadPendingAsync(Action refresh)
    {
        var rows = new List<PreferenceRow>();
        if (await Task.Run(() => updates.NeedsRestart)) rows.Add(new InformationRow(T("Restart pending"), T("Restart the PC to finish installing")));
        rows.Add(new ActionRow(T("Look for updates"), T("Check"), () => SearchAsync(refresh), T("It may take a minute.")));
        if (pending is null) return rows;
        if (pending.Count == 0)
        {
            rows.Add(new InformationRow(T("Everything up to date"), ""));
            return rows;
        }
        rows.AddRange(pending.Select(title => new ActionRow(title, T("Install ↗"), () =>
        {
            openWindowsPage("windowsupdate");
            return Task.CompletedTask;
        }, T("The installation requires administrator and is done by Windows."))));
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
            ? [new InformationRow(T("None recorded"), "")]
            : recent.Select(update => (PreferenceRow)new InformationRow(update.Title, update.IsInstalled ? RegionalDisplay.Current.FormatDate(update.Date) : T($"{RegionalDisplay.Current.FormatDate(update.Date)}, failed"))).ToList();
    }
}
