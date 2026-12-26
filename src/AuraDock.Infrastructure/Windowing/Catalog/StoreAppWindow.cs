using System.Collections.Concurrent;

namespace AuraDock.Infrastructure.Windowing.Catalog;

// Many Store apps, such as the calculator, live in a window that belongs to one shared Windows process.
internal static class StoreAppWindow
{
    public const string HostName = "ApplicationFrameHost";

    private const string AppsFolder = "shell:AppsFolder";
    private static readonly ConcurrentDictionary<string, string> Names = new();

    public static (string Name, string Target)? Find(nint window)
    {
        var id = WindowAppId.Read(window);
        if (id.Length == 0) return null;
        return Names.GetOrAdd(id, StartAppName.Read) is { Length: > 0 } name ? (name, $@"{AppsFolder}\{id}") : null;
    }
}
