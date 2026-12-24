namespace AuraDock.UseCases.Terminal.Plugins;

public readonly record struct Highlight(int Start, int Length, HighlightKind Kind);
