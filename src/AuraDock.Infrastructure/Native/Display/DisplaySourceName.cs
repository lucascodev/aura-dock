using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4, CharSet = CharSet.Unicode)]
internal struct DisplaySourceName
{
    public DisplayRequest Request;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Device;
}
