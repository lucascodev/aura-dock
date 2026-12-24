using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Processes;

[StructLayout(LayoutKind.Explicit, Size = 24)]
internal struct PdhCounterItem
{
    [FieldOffset(0)] public nint Name;
    [FieldOffset(8)] public uint Status;
    [FieldOffset(16)] public double Value;
}
