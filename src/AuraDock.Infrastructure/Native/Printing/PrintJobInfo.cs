using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Printing;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct PrintJobInfo
{
    public uint Id;
    [MarshalAs(UnmanagedType.LPWStr)] public string? Printer;
    [MarshalAs(UnmanagedType.LPWStr)] public string? Machine;
    [MarshalAs(UnmanagedType.LPWStr)] public string? User;
    [MarshalAs(UnmanagedType.LPWStr)] public string? Document;
    [MarshalAs(UnmanagedType.LPWStr)] public string? DataType;
    [MarshalAs(UnmanagedType.LPWStr)] public string? StatusText;
    public uint Status;
    public uint Priority;
    public uint Position;
    public uint TotalPages;
    public uint PrintedPages;
    // The date and time, in eight parts of two bytes.
    public ulong SubmittedDate;
    public ulong SubmittedTime;
}
