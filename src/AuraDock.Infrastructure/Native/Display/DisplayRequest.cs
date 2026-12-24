using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal struct DisplayRequest
{
    public uint Type;
    public uint Size;
    public long Adapter;
    public uint Id;
}
