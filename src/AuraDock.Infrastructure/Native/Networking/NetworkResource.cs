using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Networking;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct NetworkResource
{
    public uint Scope;
    public uint Type;
    public uint DisplayType;
    public uint Usage;
    [MarshalAs(UnmanagedType.LPWStr)] public string? LocalName;
    [MarshalAs(UnmanagedType.LPWStr)] public string? RemoteName;
    [MarshalAs(UnmanagedType.LPWStr)] public string? Comment;
    [MarshalAs(UnmanagedType.LPWStr)] public string? Provider;
}
