using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Printing;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct PrinterSummary
{
    [MarshalAs(UnmanagedType.LPWStr)] public string Name;
    [MarshalAs(UnmanagedType.LPWStr)] public string? Server;
    public uint Attributes;
}
