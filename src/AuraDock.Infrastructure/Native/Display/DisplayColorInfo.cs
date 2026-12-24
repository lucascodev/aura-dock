using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal struct DisplayColorInfo
{
    public const uint SupportedFlag = 0x1;
    public const uint EnabledFlag = 0x2;

    public DisplayRequest Request;
    public uint Flags;
    public uint Encoding;
    public uint BitsPerChannel;
}
