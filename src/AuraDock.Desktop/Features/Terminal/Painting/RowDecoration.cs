namespace AuraDock.Desktop.Features.Terminal.Painting;

// Everything drawn over a line that is not part of what the shell wrote. Equal values mean that nothing needs to be drawn again.
internal sealed record RowDecoration
{
    public (int From, int To)? Selection { get; init; }
    public (int From, int To)? Link { get; init; }
    public CommandMark Mark { get; init; }
    public int GhostColumn { get; init; }
    public string Ghost { get; init; } = "";
    public RowHighlights? Highlights { get; init; }
}
