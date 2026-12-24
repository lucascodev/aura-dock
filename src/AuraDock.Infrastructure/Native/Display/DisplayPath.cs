using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

// DISPLAYCONFIG_PATH_INFO, reduced to what identifies the two ends of the connection.
[StructLayout(LayoutKind.Explicit, Size = 72)]
internal struct DisplayPath
{
    [FieldOffset(0)] public long SourceAdapter;
    [FieldOffset(8)] public uint SourceId;
    [FieldOffset(20)] public long TargetAdapter;
    [FieldOffset(28)] public uint TargetId;
}
