using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[ComImport, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPropertyStore
{
    [PreserveSig]
    int GetCount(out uint count);

    [PreserveSig]
    int GetAt(uint index, out PropertyKey key);

    [PreserveSig]
    int GetValue(ref PropertyKey key, out PropertyValue value);

    [PreserveSig]
    int SetValue(ref PropertyKey key, ref PropertyValue value);

    [PreserveSig]
    int Commit();
}
