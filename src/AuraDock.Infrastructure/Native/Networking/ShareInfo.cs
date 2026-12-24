using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Networking;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct ShareInfo
{
    [MarshalAs(UnmanagedType.LPWStr)] public string Name;
    public uint Type;
    [MarshalAs(UnmanagedType.LPWStr)] public string Remark;
}
