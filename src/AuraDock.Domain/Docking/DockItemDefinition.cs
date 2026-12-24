namespace AuraDock.Domain.Docking;

public sealed record DockItemDefinition
{
    public DockEntryKind Kind { get; init; } = DockEntryKind.App;
    public string Name { get; init; } = "";
    public string Process { get; init; } = "";
    public string? Path { get; init; }
    public string? StartApp { get; init; }
    public bool FullIcon { get; init; }
}
