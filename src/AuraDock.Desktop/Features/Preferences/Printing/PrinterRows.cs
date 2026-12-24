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
        new LiveRows("Impressora padrão, fila e página de teste", ReadAsync, "", "Lendo impressoras…"),
        new HeadingRow("Mais opções"),
        new ActionRow("Adicionar impressora ou scanner", "Windows ↗", () => RowActions.Run(() => openWindowsPage("printers")))
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var all = await Task.Run(printers.GetAll);
        if (all.Count == 0) return [new InformationRow("Nenhuma impressora instalada", "")];
        var current = all.FirstOrDefault(printer => printer.Name == selected) ?? all.FirstOrDefault(printer => printer.IsDefault) ?? all[0];
        // A printer of the network may be offline, and its other actions still have to appear.
        var (jobs, problem) = await Task.Run(() => ReadJobs(current.Name));

        var rows = new List<PreferenceRow>
        {
            new ChoiceRow("Impressora padrão", () => all.Select(printer => new ChoiceItem(printer.Name, printer.IsDefault, () => RowActions.ChangeAsync(() => printers.SetDefault(printer.Name), refresh))).ToList(), "Ao escolher, o Windows para de trocar a padrão sozinho."),
            new HeadingRow("Cuidar de uma impressora"),
            new ChoiceRow("Impressora", () => all.Select(printer => new ChoiceItem(printer.Name, printer.Name == current.Name, () => Select(printer.Name, refresh))).ToList())
        };
        if (problem.Length > 0) rows.Add(new InformationRow("Fila indisponível", problem));
        else if (jobs.Count == 0) rows.Add(new InformationRow("Nenhum documento na fila", ""));
        rows.AddRange(jobs.Select(job => new ActionRow(job.Document, "Cancelar", () => RowActions.ChangeAsync(() => printers.Cancel(current.Name, job), refresh), $"{job.Pages} páginas, {job.User}")));
        rows.Add(new ActionRow("Fila de impressão", "Atualizar", () => RowActions.Run(refresh)));
        rows.Add(new ActionRow("Página de teste", "Imprimir", () => RowActions.Run(() => printers.PrintTestPage(current.Name))));
        rows.Add(new ActionRow("Papel, qualidade e cor", "Abrir", () => RowActions.Run(() => printers.ShowPreferences(current.Name)), "Abre a janela do fabricante."));
        rows.Add(new ActionRow($"Remover {current.Name}", "Remover", () => RowActions.Run(() => Remove(current.Name)), "Depois de remover, use Atualizar."));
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
        if (Confirmation.Ask(owner, $"Remover {printer} deste PC?", "Remover impressora")) printers.Remove(printer);
    }

    private Task Select(string printer, Action refresh)
    {
        selected = printer;
        return RowActions.Run(refresh);
    }
}
