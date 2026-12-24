namespace AuraDock.UseCases.Computer.Printing;

public interface IPrinters
{
    IReadOnlyList<Printer> GetAll();
    IReadOnlyList<PrintJob> GetJobs(string printer);
    void SetDefault(string printer);
    void Cancel(string printer, PrintJob job);
    void PrintTestPage(string printer);
    void ShowPreferences(string printer);
    void Remove(string printer);
}
