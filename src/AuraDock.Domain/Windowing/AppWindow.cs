namespace AuraDock.Domain.Windowing;

public sealed record AppWindow(
    nint Handle,
    string ProcessName,
    string ProcessPath,
    bool IsFullscreen,
    bool IsMinimized,
    bool IsMaximized,
    ScreenRect Bounds)
{
    private const string StorePrefix = "shell:";

    public string Title { get; init; } = "";

    public bool IsPinned { get; init; }

    // Drawn over the screen by recorders and video cards, without being an app to switch to.
    public bool IsOverlay { get; init; }

    // Only for sites installed as apps.
    public WebApp? WebApp { get; init; }

    public bool IsStoreApp => ProcessPath.StartsWith(StorePrefix, StringComparison.OrdinalIgnoreCase);

    // What opens the app and has its icon.
    public string Target => WebApp?.Target ?? ProcessPath;

    public bool IsShellItem => WebApp is not null || IsStoreApp;

    // Windows with the same key belong to the same app.
    public string AppKey => WebApp?.Id ?? ProcessName;

    public bool IsSameApp(AppWindow other) => AppKey.Equals(other.AppKey, StringComparison.OrdinalIgnoreCase);
}
