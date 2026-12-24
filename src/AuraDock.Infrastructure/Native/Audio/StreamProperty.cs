using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Audio;

[StructLayout(LayoutKind.Sequential)]
internal struct StreamProperty
{
    public const int Get = 0x1;

    public Guid Set;
    public int Id;
    public int Flags;
}
