using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Windowing;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct WindowClass
{
    public int Length;
    public uint Style;
    public nint Procedure;
    public int ClassExtra;
    public int WindowExtra;
    public nint Instance;
    public nint Icon;
    public nint Cursor;
    public nint Background;
    [MarshalAs(UnmanagedType.LPWStr)] public string? MenuName;
    [MarshalAs(UnmanagedType.LPWStr)] public string ClassName;
    public nint SmallIcon;
}
