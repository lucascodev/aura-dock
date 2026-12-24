using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal readonly struct PropertyKey(Guid format, int id)
{
    public readonly Guid Format = format;
    public readonly int Id = id;
}
