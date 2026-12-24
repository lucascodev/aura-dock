using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Processes;

namespace AuraDock.Infrastructure.Computer.Machine;

internal static class PhysicalMemory
{
    public static (long Total, long Available) Read()
    {
        var status = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() };
        return Kernel32.GlobalMemoryStatusEx(ref status) ? ((long)status.TotalPhysical, (long)status.AvailablePhysical) : (0, 0);
    }
}
