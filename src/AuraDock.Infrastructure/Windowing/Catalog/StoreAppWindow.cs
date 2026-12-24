using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.ShellObjects;

namespace AuraDock.Infrastructure.Windowing.Catalog;

// Many Store apps, such as the calculator, live in a window that belongs to one shared Windows process.
internal static class StoreAppWindow
{
    public const string HostName = "ApplicationFrameHost";

    private const string AppsFolder = "shell:AppsFolder";
    private static readonly PropertyKey AppIdKey = new(new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), 5);
    private static readonly ConcurrentDictionary<string, string> Names = new();

    public static (string Name, string Target)? Find(nint window)
    {
        var id = ReadAppId(window);
        if (id.Length == 0) return null;
        return Names.GetOrAdd(id, ReadName) is { Length: > 0 } name ? (name, $@"{AppsFolder}\{id}") : null;
    }

    private static string ReadAppId(nint window)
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

    private static string ReadName(string id)
    {
        try
        {
            var type = Type.GetTypeFromProgID("Shell.Application");
            if (type is null) return "";
            dynamic shell = Activator.CreateInstance(type)!;
            dynamic? item = shell.NameSpace(AppsFolder).ParseName(id);
            return item?.Name as string ?? "";
        }
        catch (Exception exception) when (exception is COMException or IOException or ArgumentException)
        {
            return "";
        }
    }
}
