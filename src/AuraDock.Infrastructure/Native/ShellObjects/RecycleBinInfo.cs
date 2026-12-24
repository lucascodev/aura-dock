using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[StructLayout(LayoutKind.Sequential)]
internal struct RecycleBinInfo
{
    public int Length;
    public long Bytes;
    public long Count;
}
