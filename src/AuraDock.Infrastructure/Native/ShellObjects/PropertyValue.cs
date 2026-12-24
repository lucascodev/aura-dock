using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[StructLayout(LayoutKind.Sequential)]
internal struct PropertyValue
{
    private const ushort TextKind = 31;
    private const ushort IdentifierKind = 72;

    private readonly ushort kind;
    private readonly ushort reserved1;
    private readonly ushort reserved2;
    private readonly ushort reserved3;
    private readonly nint first;
    private readonly nint second;

    public readonly string Text => kind == TextKind ? Marshal.PtrToStringUni(first) ?? "" : "";
    public readonly Guid Identifier => kind == IdentifierKind ? Marshal.PtrToStructure<Guid>(first) : Guid.Empty;
}
