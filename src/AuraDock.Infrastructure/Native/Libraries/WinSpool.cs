using System.Runtime.InteropServices;
using System.Text;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class WinSpool
{
    public const uint LocalPrinters = 0x2;
    public const uint ConnectedPrinters = 0x4;
    public const uint DeleteJob = 5;

    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool EnumPrintersW(uint flags, string? name, uint level, nint buffer, uint length, out uint needed, out uint count);
    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool GetDefaultPrinterW(StringBuilder? name, ref uint length);
    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool SetDefaultPrinterW(string name);
    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool OpenPrinterW(string name, out nint printer, nint defaults);
    [DllImport("winspool.drv", SetLastError = true)] public static extern bool ClosePrinter(nint printer);
    [DllImport("winspool.drv", SetLastError = true)] public static extern bool EnumJobsW(nint printer, uint first, uint maximum, uint level, nint buffer, uint length, out uint needed, out uint count);
    [DllImport("winspool.drv", SetLastError = true)] public static extern bool SetJobW(nint printer, uint job, uint level, nint info, uint command);
}
