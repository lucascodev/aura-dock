using AuraDock.Domain.Terminal.Cells;

namespace AuraDock.UseCases.Terminal.Commands;

// The command being typed, with the place on screen of each of its characters.
public sealed record CommandInput(string Text, int Cursor, IReadOnlyList<(TerminalLine Line, int Column)> Places)
{
    public bool IsCursorAtEnd => Cursor >= Text.Length;
}
