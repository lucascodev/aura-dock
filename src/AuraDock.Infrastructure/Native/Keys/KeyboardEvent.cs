using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Keys;

[StructLayout(LayoutKind.Sequential)]
internal struct KeyboardEvent
{
    public uint Key;
    public uint Scan;
    public uint Flags;
    public uint Time;
    public nuint Extra;
}
