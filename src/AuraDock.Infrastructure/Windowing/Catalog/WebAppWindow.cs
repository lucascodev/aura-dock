using System.Collections.Concurrent;
using AuraDock.Domain.Windowing;

namespace AuraDock.Infrastructure.Windowing.Catalog;

internal static class WebAppWindow
{
    // Shared by Chrome, Edge and the other browsers made from Chromium.
    private const string BrowserClassPrefix = "Chrome_WidgetWin_";
    private const long RetryMs = 5_000;

    private static readonly ConcurrentDictionary<string, WebApp> Known = new();
    private static readonly ConcurrentDictionary<string, long> Missing = new();

    // Without a place in the Start menu there is no name nor icon to show, and the window stays with the browser.
    public static WebApp? Find(nint window)
    {
        if (!WindowInspector.GetClassName(window).StartsWith(BrowserClassPrefix, StringComparison.Ordinal)) return null;
        var id = WindowAppId.Read(window);
        if (!WebApp.IsId(id)) return null;
        if (Known.TryGetValue(id, out var known)) return known;

        // The window of an app that was just installed can come before its shortcut.
        if (Missing.TryGetValue(id, out var retryAt) && Environment.TickCount64 < retryAt) return null;
        var name = StartAppName.Read(id);
        if (name.Length > 0) return Known[id] = new WebApp(id, name);
        Missing[id] = Environment.TickCount64 + RetryMs;
        return null;
    }
}
