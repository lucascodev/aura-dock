using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Processes;

[StructLayout(LayoutKind.Sequential)]
internal struct ExtendedStartupInfo
{
    public int Length;
    public nint Reserved;
    public nint Desktop;
    public nint Title;
    public int Left;
    public int Top;
    public int Width;
    public int Height;
    public int CharacterColumns;
    public int CharacterRows;
    public int FillAttribute;
    public int Flags;
    public short ShowWindow;
    public short ReservedLength;
    public nint ReservedBytes;
    public nint Input;
    public nint Output;
    public nint Error;
    public nint Attributes;
}
