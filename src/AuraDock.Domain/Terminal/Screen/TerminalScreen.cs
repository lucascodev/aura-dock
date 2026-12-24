using AuraDock.Domain.Terminal.Cells;

namespace AuraDock.Domain.Terminal.Screen;

// The visible part, plus the lines that already scrolled out of it.
public sealed class TerminalScreen
{
    private readonly List<TerminalLine> lines = [];
    private readonly int maximumHistory;
    private (int Row, int Column, CellStyle Style) saved = (0, 0, CellStyle.Default);
    private bool isWrapPending;

    public TerminalScreen(int columns, int rows, int maximumHistory)
    {
        this.maximumHistory = maximumHistory;
        Columns = columns;
        Rows = rows;
        BottomMargin = rows - 1;
        for (var i = 0; i < rows; i++) lines.Add(new TerminalLine(columns, CellStyle.Default));
    }

    public int Columns { get; private set; }
    public int Rows { get; private set; }
    public int CursorRow { get; private set; }
    public int CursorColumn { get; private set; }
    public int TopMargin { get; private set; }
    public int BottomMargin { get; private set; }
    public CellStyle Style { get; set; } = CellStyle.Default;

    public int HistoryCount => lines.Count - Rows;
    public int LineCount => lines.Count;
    public TerminalLine CursorLine => GetRow(CursorRow);

    public TerminalLine GetLine(int index) => lines[index];

    public TerminalLine GetRow(int row) => lines[HistoryCount + row];

    // Searched from the end, where the lines in use are.
    public int IndexOf(TerminalLine line) => lines.LastIndexOf(line);

    public void Write(int character, int width, TerminalModes modes)
    {
        if (isWrapPending && modes.WrapsLines)
        {
            CursorLine.IsWrapped = true;
            CursorColumn = 0;
            LineFeed();
        }
        isWrapPending = false;
        if (width == 2 && CursorColumn == Columns - 1)
        {
            if (!modes.WrapsLines) return;
            CursorLine.IsWrapped = true;
            CursorColumn = 0;
            LineFeed();
        }

        var line = CursorLine;
        if (modes.InsertsCharacters) line.InsertBlanks(CursorColumn, width, Style.ForErasing());
        ClearHalves(line, CursorColumn);
        if (width == 2) ClearHalves(line, CursorColumn + 1);
        line[CursorColumn] = new TerminalCell(character, Style);
        if (width == 2) line[CursorColumn + 1] = new TerminalCell(TerminalCell.Continuation, Style);

        if (CursorColumn + width >= Columns)
        {
            CursorColumn = Columns - 1;
            isWrapPending = true;
        }
        else
        {
            CursorColumn += width;
        }
    }

    public void MoveTo(int row, int column)
    {
        CursorRow = Math.Clamp(row, 0, Rows - 1);
        CursorColumn = Math.Clamp(column, 0, Columns - 1);
        isWrapPending = false;
    }

    // Moving up and down stops at the scroll margins when the cursor starts between them.
    public void MoveBy(int rows, int columns)
    {
        var lowest = CursorRow >= TopMargin ? TopMargin : 0;
        var highest = CursorRow <= BottomMargin ? BottomMargin : Rows - 1;
        MoveTo(Math.Clamp(CursorRow + rows, lowest, highest), CursorColumn + columns);
    }

    public void CarriageReturn() => MoveTo(CursorRow, 0);

    public void LineFeed()
    {
        isWrapPending = false;
        if (CursorRow == BottomMargin) ScrollUp(1);
        else if (CursorRow < Rows - 1) CursorRow++;
    }

    public void ReverseLineFeed()
    {
        isWrapPending = false;
        if (CursorRow == TopMargin) ScrollDown(1);
        else if (CursorRow > 0) CursorRow--;
    }

    public void Tab() => MoveTo(CursorRow, Math.Min(Columns - 1, ((CursorColumn / 8) + 1) * 8));

    public void BackTab() => MoveTo(CursorRow, Math.Max(0, (CursorColumn - 1) / 8 * 8));

    public void SetMargins(int top, int bottom)
    {
        top = Math.Clamp(top, 0, Rows - 1);
        bottom = Math.Clamp(bottom, 0, Rows - 1);
        if (top >= bottom) return;
        TopMargin = top;
        BottomMargin = bottom;
    }

    public void ScrollUp(int count)
    {
        for (var i = 0; i < Math.Min(count, BottomMargin - TopMargin + 1); i++)
        {
            var blank = new TerminalLine(Columns, Style.ForErasing());
            // Only what leaves by the top of the whole window is worth keeping.
            if (TopMargin == 0 && maximumHistory > 0)
            {
                lines.Insert(HistoryCount + BottomMargin + 1, blank);
                if (HistoryCount > maximumHistory) TrimHistory();
                continue;
            }
            var first = HistoryCount;
            lines.RemoveAt(first + TopMargin);
            lines.Insert(first + BottomMargin, blank);
        }
    }

    public void ScrollDown(int count)
    {
        for (var i = 0; i < Math.Min(count, BottomMargin - TopMargin + 1); i++)
        {
            var first = HistoryCount;
            lines.RemoveAt(first + BottomMargin);
            lines.Insert(first + TopMargin, new TerminalLine(Columns, Style.ForErasing()));
        }
    }

    public void InsertLines(int count) => WithTopAtCursor(() => ScrollDown(count));

    public void DeleteLines(int count) => WithTopAtCursor(() => ScrollInside(count));

    public void InsertCharacters(int count) => CursorLine.InsertBlanks(CursorColumn, count, Style.ForErasing());

    public void DeleteCharacters(int count) => CursorLine.Delete(CursorColumn, count, Style.ForErasing());

    public void EraseCharacters(int count) => CursorLine.Fill(CursorColumn, CursorColumn + count, Style.ForErasing());

    public void EraseInLine(int mode)
    {
        isWrapPending = false;
        var (from, to) = mode switch
        {
            0 => (CursorColumn, Columns),
            1 => (0, CursorColumn + 1),
            _ => (0, Columns)
        };
        CursorLine.Fill(from, to, Style.ForErasing());
        if (to == Columns) CursorLine.IsWrapped = false;
    }

    public void EraseInScreen(int mode)
    {
        if (mode == 3)
        {
            lines.RemoveRange(0, HistoryCount);
            return;
        }
        var (from, to) = mode switch
        {
            0 => (CursorRow + 1, Rows),
            1 => (0, CursorRow),
            _ => (0, Rows)
        };
        // Erased lines are replaced, so marks and colors of what was there do not appear over the new text.
        if (mode == 0 && CursorColumn == 0) from = CursorRow;
        else if (mode is 0 or 1) EraseInLine(mode);
        isWrapPending = false;
        for (var row = from; row < to; row++) lines[HistoryCount + row] = new TerminalLine(Columns, Style.ForErasing());
    }

    public void Save() => saved = (CursorRow, CursorColumn, Style);

    public void Restore()
    {
        MoveTo(saved.Row, saved.Column);
        Style = saved.Style;
    }

    public void Resize(int columns, int rows)
    {
        foreach (var line in lines) line.Resize(columns);
        // Empty lines below the cursor go first, so the text on screen stays where it is.
        while (Rows > rows)
        {
            if (CursorRow < Rows - 1 && lines[^1].IsBlank)
            {
                lines.RemoveAt(lines.Count - 1);
            }
            else if (maximumHistory == 0)
            {
                lines.RemoveAt(0);
                CursorRow = Math.Max(0, CursorRow - 1);
            }
            else
            {
                CursorRow = Math.Max(0, CursorRow - 1);
            }
            Rows--;
        }
        while (Rows < rows)
        {
            lines.Add(new TerminalLine(columns, CellStyle.Default));
            Rows++;
        }
        Columns = columns;
        TopMargin = 0;
        BottomMargin = rows - 1;
        MoveTo(CursorRow, CursorColumn);
        TrimHistory();
    }

    private void ScrollInside(int count)
    {
        for (var i = 0; i < Math.Min(count, BottomMargin - TopMargin + 1); i++)
        {
            var first = HistoryCount;
            lines.RemoveAt(first + TopMargin);
            lines.Insert(first + BottomMargin, new TerminalLine(Columns, Style.ForErasing()));
        }
    }

    private void WithTopAtCursor(Action scroll)
    {
        if (CursorRow < TopMargin || CursorRow > BottomMargin) return;
        var top = TopMargin;
        TopMargin = CursorRow;
        scroll();
        TopMargin = top;
        CursorColumn = 0;
        isWrapPending = false;
    }

    private void TrimHistory()
    {
        // Removing in blocks keeps long outputs fast.
        if (HistoryCount > maximumHistory + (maximumHistory / 10)) lines.RemoveRange(0, HistoryCount - maximumHistory);
    }

    // Writing over half of a wide character removes the other half.
    private static void ClearHalves(TerminalLine line, int column)
    {
        var cell = line[column];
        if (cell.IsContinuation && column > 0) line[column - 1] = TerminalCell.Blank(cell.Style);
        else if (column + 1 < line.Width && line[column + 1].IsContinuation) line[column + 1] = TerminalCell.Blank(cell.Style);
    }
}
