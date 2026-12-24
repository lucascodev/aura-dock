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

    public bool IsStoreApp => ProcessPath.StartsWith(StorePrefix, StringComparison.OrdinalIgnoreCase);
}
