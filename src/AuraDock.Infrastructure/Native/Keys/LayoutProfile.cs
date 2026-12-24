using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Keys;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct LayoutProfile
{
    public const uint IsDefault = 0x1;
    public const uint IsDisabled = 0x2;

    public uint Type;
    public ushort Language;
    public Guid Service;
    public Guid Profile;
    public Guid Category;
    public uint SubstituteLayout;
    public uint Flags;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Id;
}
