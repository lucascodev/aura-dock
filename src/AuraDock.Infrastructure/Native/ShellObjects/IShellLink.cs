using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

// Only the first method, because nothing else of a link is read.
[ComImport, Guid("000214f9-0000-0000-c000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellLink
{
    [PreserveSig] int GetPath([Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] char[] path, int size, nint details, uint flags);
}
