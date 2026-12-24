using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Processes;

[StructLayout(LayoutKind.Sequential)]
internal struct ConsoleSize
{
    public short Columns;
    public short Rows;
}
