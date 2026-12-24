using AuraDock.UseCases.Computer.Printing;

namespace AuraDock.Desktop.Features.Preferences.Printing;

internal sealed class PrintersPage(IPrinters printers, PageContext page) : IPreferencePage
{
    private readonly PrinterRows rows = new(printers, page.OpenWindows, page.Owner);

    public PreferencePage Create() => new(T("Printers"), "\uE749", "#8E8E93", rows.Create);
}
