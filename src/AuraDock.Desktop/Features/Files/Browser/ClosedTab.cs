namespace AuraDock.Desktop.Features.Files.Browser;

// What is needed to open a tab again: its place, its folders and which of them was in use.
internal sealed record ClosedTab(int Index, IReadOnlyList<ClosedSide> Sides, int Active);
