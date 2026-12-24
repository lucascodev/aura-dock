using System.Text;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Windowing.Catalog;

internal static class ProcessPath
{
    public static string Get(uint processId)
    {
        var process = Kernel32.OpenProcess(Kernel32.QueryLimitedInformation, false, processId);
        if (process == 0) return "";
        try
        {
            var path = new StringBuilder(1024);
            var length = (uint)path.Capacity;
            return Kernel32.QueryFullProcessImageNameW(process, 0, path, ref length) ? path.ToString() : "";
        }
        finally
        {
            Kernel32.CloseHandle(process);
        }
    }
}
