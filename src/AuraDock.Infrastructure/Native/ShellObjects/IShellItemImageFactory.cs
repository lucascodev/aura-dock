using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Drawing;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellItemImageFactory
{
    [PreserveSig]
    int GetImage(NativeSize size, int flags, out nint bitmap);
}
