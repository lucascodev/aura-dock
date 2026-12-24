using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[StructLayout(LayoutKind.Sequential)]
internal struct CopyData
{
    public nint Kind;
    public int Length;
    public nint Data;
}
