namespace AuraDock.UseCases.Terminal.Emulation;

// Old apps draw boxes by sending letters in a special alphabet.
internal static class LineDrawing
{
    private const string Letters = "`afgjklmnopqrstuvwxyz{|}~";
    private const string Drawings = "◆▒°±┘┐┌└┼⎺⎻─⎼⎽├┤┴┬│≤≥π≠£·";

    public static int Translate(int character)
    {
        var index = character < 128 ? Letters.IndexOf((char)character) : -1;
        return index < 0 ? character : Drawings[index];
    }
}
