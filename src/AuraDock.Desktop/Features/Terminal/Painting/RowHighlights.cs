using AuraDock.UseCases.Terminal.Plugins;

namespace AuraDock.Desktop.Features.Terminal.Painting;

// The colors belong to one version of the line, and stop being valid when its text changes.
internal sealed class RowHighlights(int width, int version) : IEquatable<RowHighlights>
{
    private readonly HighlightKind?[] kinds = new HighlightKind?[width];

    public int Version => version;

    public HighlightKind? this[int column]
    {
        get => column < kinds.Length ? kinds[column] : null;
        set => kinds[column] = value;
    }

    public bool Equals(RowHighlights? other) => other is not null && kinds.AsSpan().SequenceEqual(other.kinds);

    public override bool Equals(object? other) => Equals(other as RowHighlights);

    public override int GetHashCode() => kinds.Length;
}
