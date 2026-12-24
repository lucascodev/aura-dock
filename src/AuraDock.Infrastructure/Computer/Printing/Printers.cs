using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Printing;
using AuraDock.UseCases.Computer.Printing;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Printing;

public sealed class Printers : IPrinters
{
    private const string WindowsKey = @"Software\Microsoft\Windows NT\CurrentVersion\Windows";
    private const uint SummaryLevel = 4;
    private const uint JobLevel = 1;
    private const uint MaximumJobs = 100;

    private delegate bool Reader(nint buffer, uint length, out uint needed, out uint count);

    public IReadOnlyList<Printer> GetAll()
    {
        var current = GetDefault();
        return ReadAll<PrinterSummary>((nint buffer, uint length, out uint needed, out uint count) =>
                WinSpool.EnumPrintersW(WinSpool.LocalPrinters | WinSpool.ConnectedPrinters, null, SummaryLevel, buffer, length, out needed, out count))
            .Select(printer => new Printer(printer.Name, printer.Name == current))
            .OrderBy(printer => printer.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public IReadOnlyList<PrintJob> GetJobs(string printer) => Use(printer, handle => ReadAll<PrintJobInfo>((nint buffer, uint length, out uint needed, out uint count) =>
            WinSpool.EnumJobsW(handle, 0, MaximumJobs, JobLevel, buffer, length, out needed, out count))
        .Select(job => new PrintJob((int)job.Id, job.Document ?? T("Document"), job.User ?? "", (int)job.TotalPages))
        .ToList());

    public void SetDefault(string printer)
    {
        // Otherwise Windows changes the default again after the next document.
        UserRegistry.Write(WindowsKey, "LegacyDefaultPrinterMode", 1);
        if (!WinSpool.SetDefaultPrinterW(printer)) throw new Win32Exception();
    }

    public void Cancel(string printer, PrintJob job) => Use(printer, handle => WinSpool.SetJobW(handle, (uint)job.Id, 0, 0, WinSpool.DeleteJob) ? true : throw new Win32Exception());

    public void PrintTestPage(string printer) => RunPrinterTool("/k", printer);

    public void ShowPreferences(string printer) => RunPrinterTool("/e", printer);

    public void Remove(string printer) => RunPrinterTool(printer.StartsWith(@"\\", StringComparison.Ordinal) ? "/dn" : "/dl", printer);

    private static string GetDefault()
    {
        uint length = 0;
        WinSpool.GetDefaultPrinterW(null, ref length);
        if (length == 0) return "";
        var name = new StringBuilder((int)length);
        return WinSpool.GetDefaultPrinterW(name, ref length) ? name.ToString() : "";
    }

    private static T Use<T>(string printer, Func<nint, T> action)
    {
        if (!WinSpool.OpenPrinterW(printer, out var handle, 0)) throw new Win32Exception();
        try
        {
            return action(handle);
        }
        finally
        {
            WinSpool.ClosePrinter(handle);
        }
    }

    // The first call only says how much space the list needs.
    private static List<T> ReadAll<T>(Reader read) where T : struct
    {
        read(0, 0, out var needed, out _);
        if (needed == 0) return [];
        var buffer = Marshal.AllocHGlobal((int)needed);
        try
        {
            if (!read(buffer, needed, out _, out var count)) return [];
            var size = Marshal.SizeOf<T>();
            return Enumerable.Range(0, (int)count).Select(index => Marshal.PtrToStructure<T>(buffer + index * size)).ToList();
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    private static void RunPrinterTool(string action, string printer)
    {
        // A printer shared by another computer chooses its own name.
        if (printer.Contains('"')) throw new InvalidOperationException(T("The name of this printer has quotation marks. Use the Windows settings."));
        var arguments = $"printui.dll,PrintUIEntry {action} /n \"{printer}\"";
        SystemProgram.Open("rundll32.exe", arguments);
    }
}
