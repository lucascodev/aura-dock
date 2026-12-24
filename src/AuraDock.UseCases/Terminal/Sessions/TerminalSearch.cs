using AuraDock.Domain.Terminal.Cells;
using AuraDock.Domain.Terminal.Screen;

namespace AuraDock.UseCases.Terminal.Sessions;

public static class TerminalSearch
{
    // Goes from a line towards the start or the end, and then continues from the other side.
    public static (int Index, int From, int To)? Find(TerminalScreen screen, string query, int start, bool goesUp)
    {
        if (query.Length == 0) return null;
        for (var step = 1; step <= screen.LineCount; step++)
        {
            var index = (((start + (goesUp ? -step : step)) % screen.LineCount) + screen.LineCount) % screen.LineCount;
            var line = screen.GetLine(index);
            var position = line.GetText().IndexOf(query, StringComparison.CurrentCultureIgnoreCase);
            if (position < 0) continue;
            var from = GetColumn(line, position);
            return (index, from, GetColumn(line, position + query.Length));
        }
        return null;
    }

    // Wide characters take two columns but are a single one in the text.
    public static int GetColumn(TerminalLine line, int position)
    {
        var length = 0;
        for (var column = 0; column < line.Width; column++)
        {
            if (line[column].IsContinuation) continue;
            if (length >= position) return column;
            length += line[column].Character > 0xFFFF ? 2 : 1;
        }
        return line.Width;
    }

    public static int GetPosition(TerminalLine line, int column) => line.GetText(0, column).Length;
}
