using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Printing;

namespace AuraDock.Desktop.Features.Preferences.Printing;

internal sealed class PrinterRows(IPrinters printers, Action<string> openWindowsPage, Window owner)
{
    private string selected = "";

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new LiveRows(T("Default printer, queue and test page"), ReadAsync, "", T("Reading printers…")),
        new HeadingRow(T("More options")),
        new ActionRow(T("Add a printer or scanner"), "Windows ↗", () => RowActions.Run(() => openWindowsPage("printers")))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var all = await Task.Run(printers.GetAll);
        if (all.Count == 0) return [new InformationRow(T("No printer installed"), "")];
        var current = all.FirstOrDefault(printer => printer.Name == selected) ?? all.FirstOrDefault(printer => printer.IsDefault) ?? all[0];
        // A printer of the network may be offline, and its other actions still have to appear.
        var (jobs, problem) = await Task.Run(() => ReadJobs(current.Name));

        var rows = new List<PreferenceRow>
        {
            new ChoiceRow(T("Default printer"), () => all.Select(printer => new ChoiceItem(printer.Name, printer.IsDefault, () => RowActions.ChangeAsync(() => printers.SetDefault(printer.Name), refresh))).ToList(), T("When you choose one, Windows stops changing the default by itself.")),
            new HeadingRow(T("Take care of a printer")),
            new ChoiceRow(T("Printer"), () => all.Select(printer => new ChoiceItem(printer.Name, printer.Name == current.Name, () => Select(printer.Name, refresh))).ToList())
        };
        if (problem.Length > 0) rows.Add(new InformationRow(T("Queue unavailable"), problem));
        else if (jobs.Count == 0) rows.Add(new InformationRow(T("No documents in the queue"), ""));
        rows.AddRange(jobs.Select(job => new ActionRow(job.Document, T("Cancel"), () => RowActions.ChangeAsync(() => printers.Cancel(current.Name, job), refresh), T($"{job.Pages} pages, {job.User}"))));
        rows.Add(new ActionRow(T("Print queue"), T("Refresh"), () => RowActions.Run(refresh)));
        rows.Add(new ActionRow(T("Test page"), T("Print"), () => RowActions.Run(() => printers.PrintTestPage(current.Name))));
        rows.Add(new ActionRow(T("Paper, quality and color"), T("Open"), () => RowActions.Run(() => printers.ShowPreferences(current.Name)), T("Opens the window of the manufacturer.")));
        rows.Add(new ActionRow(T($"Remove {current.Name}"), T("Remove"), () => RowActions.Run(() => Remove(current.Name)), T("After removing, use Refresh.")));
        return rows;
    }

    private (IReadOnlyList<PrintJob> Jobs, string Problem) ReadJobs(string printer)
    {
        try
        {
            return (printers.GetJobs(printer), "");
        }
        catch (Exception exception) when (PreferenceGuard.IsExpected(exception))
        {
            return ([], exception.Message);
        }
    }

    private void Remove(string printer)
    {
        if (Confirmation.Ask(owner, T($"Remove {printer} from this PC?"), T("Remove printer"))) printers.Remove(printer);
    }

    private Task Select(string printer, Action refresh)
    {
        selected = printer;
        return RowActions.Run(refresh);
    }
}
