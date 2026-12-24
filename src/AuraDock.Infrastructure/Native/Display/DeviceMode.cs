using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Display;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct DeviceMode
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
    public ushort SpecificationVersion;
    public ushort DriverVersion;
    public ushort Size;
    public ushort DriverExtra;
    public uint Fields;
    public int PositionX;
    public int PositionY;
    public uint Orientation;
    public uint FixedOutput;
    public short Color;
    public short Duplex;
    public short PrintResolution;
    public short TrueTypeOption;
    public short Collate;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string FormName;
    public ushort LogicalPixels;
    public uint BitsPerPixel;
    public uint Width;
    public uint Height;
    public uint DisplayFlags;
    public uint Frequency;
    public uint ColorMethod;
    public uint ColorIntent;
    public uint MediaType;
    public uint DitherType;
    public uint FirstReserved;
    public uint SecondReserved;
    public uint PanningWidth;
    public uint PanningHeight;

    // Windows only fills it when the size is already right.
    public static DeviceMode Create() => new() { DeviceName = "", FormName = "", Size = (ushort)Marshal.SizeOf<DeviceMode>() };
}
