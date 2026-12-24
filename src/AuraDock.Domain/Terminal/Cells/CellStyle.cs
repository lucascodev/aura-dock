namespace AuraDock.Domain.Terminal.Cells;

public readonly record struct CellStyle(TerminalColor Foreground, TerminalColor Background, CellEffects Effects)
{
    public static CellStyle Default { get; } = new(TerminalColor.Default, TerminalColor.Default, CellEffects.None);

    // Erased areas take the background in use, but none of the text effects.
    public CellStyle ForErasing() => new(TerminalColor.Default, Background, CellEffects.None);
}
