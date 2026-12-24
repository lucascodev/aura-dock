namespace AuraDock.Domain.Terminal.Cells;

[Flags]
public enum CellEffects : byte
{
    None = 0,
    Bold = 1,
    Dim = 2,
    Italic = 4,
    Underline = 8,
    Inverse = 16,
    Hidden = 32,
    Strikethrough = 64
}
