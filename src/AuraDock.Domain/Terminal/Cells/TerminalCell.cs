namespace AuraDock.Domain.Terminal.Cells;

public readonly record struct TerminalCell(int Character, CellStyle Style)
{
    // The second half of a character that takes two columns.
    public const int Continuation = 0;

    public static TerminalCell Blank(CellStyle style) => new(' ', style);

    public bool IsContinuation => Character == Continuation;
}
