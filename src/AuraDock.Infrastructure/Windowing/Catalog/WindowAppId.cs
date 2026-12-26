using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;

namespace AuraDock.Infrastructure.Windowing.Catalog;

// The identity Windows uses to group windows in the taskbar.
internal static class WindowAppId
{
    private static readonly PropertyKey AppIdKey = new(new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), 5);

    public static string Read(nint window)
    {
        var interfaceId = typeof(IPropertyStore).GUID;
        if (PropertyStores.SHGetPropertyStoreForWindow(window, ref interfaceId, out var store) != 0 || store is null) return "";
        try
        {
            var key = AppIdKey;
            if (store.GetValue(ref key, out var value) != 0) return "";
            var id = value.Text;
            PropertyStores.PropVariantClear(ref value);
            return id;
        }
        finally
        {
            Marshal.ReleaseComObject(store);
        }
    }
}
