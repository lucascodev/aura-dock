using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct FileOperation
{
    public nint Window;
    public uint Function;
    [MarshalAs(UnmanagedType.LPWStr)] public string From;
    [MarshalAs(UnmanagedType.LPWStr)] public string? To;
    public ushort Flags;
    [MarshalAs(UnmanagedType.Bool)] public bool WasAborted;
    public nint NameMappings;
    [MarshalAs(UnmanagedType.LPWStr)] public string? ProgressTitle;
}
