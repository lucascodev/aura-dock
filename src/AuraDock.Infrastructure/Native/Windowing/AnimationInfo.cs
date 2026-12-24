using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential)]
internal struct AnimationInfo
{
    public uint Length;
    public int AnimatesMinimize;
}
