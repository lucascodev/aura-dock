using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4, CharSet = CharSet.Unicode)]
internal struct DisplayTargetName
{
    public DisplayRequest Request;
    public uint Flags;
    public uint Technology;
    public ushort Manufacturer;
    public ushort Product;
    public uint Connector;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string Name;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Path;
}
