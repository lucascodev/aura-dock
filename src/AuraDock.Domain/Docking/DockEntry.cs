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

    public bool BelongsTo(string processName) =>
        ProcessName.Length > 0 && ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase);
}
