namespace AuraDock.Domain.Theming.Windowing;

public sealed record SnapTheme
{
    public bool Enabled { get; init; } = true;
    public double Gap { get; init; }
    public bool ResizesTogether { get; init; } = true;
    public bool ShowPreview { get; init; } = true;
}
