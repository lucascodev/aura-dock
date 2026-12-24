using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Processes;

[StructLayout(LayoutKind.Sequential)]
internal struct ProcessInformation
{
    public nint Process;
    public nint Thread;
    public int ProcessId;
    public int ThreadId;
}
