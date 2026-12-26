using AuraDock.Domain.Windowing;

namespace AuraDock.Domain.Docking;

public sealed record DockEntry(
    DockEntryKind Kind,
    string Name = "",
    string ProcessName = "",
    string Target = "",
    bool IsShellItem = false,
    bool HasTile = true)
{
    public static DockEntry ForTarget(string name, string target) => new(DockEntryKind.App, name, "", target, true);

    // Only for minimized windows.
    public nint Window { get; init; }

    public bool IsSeparator => Kind == DockEntryKind.Separator;

    public bool BelongsTo(AppWindow window) => IsApp(window.ProcessName, window.WebApp?.Id ?? "");

    public bool IsSameApp(DockEntry other) => IsApp(other.ProcessName, other.WebAppId);

    private string WebAppId => Kind == DockEntryKind.App ? WebApp.GetId(Target) : "";

    // A site installed as an app shares the process with the browser, so there the process says nothing.
    private bool IsApp(string processName, string webAppId) => WebAppId.Length > 0 || webAppId.Length > 0
        ? WebAppId.Equals(webAppId, StringComparison.OrdinalIgnoreCase)
        : ProcessName.Length > 0 && ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase);
}
