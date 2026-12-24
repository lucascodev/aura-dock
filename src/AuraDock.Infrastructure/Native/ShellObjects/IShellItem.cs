using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellItem
{
    void BindToHandler(nint context, ref Guid handler, ref Guid interfaceId, out nint result);
    IShellItem GetParent();
    [PreserveSig] int GetDisplayName(uint form, [MarshalAs(UnmanagedType.LPWStr)] out string? name);
    uint GetAttributes(uint mask);
    int Compare(IShellItem other, uint hint);
}
