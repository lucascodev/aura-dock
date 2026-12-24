using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.ShellObjects;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class PropertyStores
{
    [DllImport("shell32.dll")]
    public static extern int SHGetPropertyStoreForWindow(nint window, ref Guid interfaceId, [MarshalAs(UnmanagedType.Interface)] out IPropertyStore? store);

    [DllImport("ole32.dll")]
    public static extern int PropVariantClear(ref PropertyValue value);
}
