using System.Text;
using AuraDock.Domain.Terminal.Cells;
using AuraDock.Domain.Terminal.Screen;

namespace AuraDock.UseCases.Terminal.Sessions;

// Lines are kept instead of numbers, so the selection follows the text while the screen scrolls.
public sealed class TerminalSelection
{
    private const string WordSeparators = " \t\"'`()[]{}<>|;,=";

    private (TerminalLine Line, int Column)? anchor;
    private (TerminalLine Line, int Column)? focus;

    public bool IsEmpty => anchor is null || focus is null || anchor == focus;

    public void Clear() => anchor = focus = null;

    public void Begin(TerminalLine line, int column)
    {
        anchor = (line, column);
        focus = anchor;
    }

    public void Extend(TerminalLine line, int column)
    {
        if (anchor is not null) focus = (line, column);
    }

    public void SelectRange(TerminalLine line, int from, int to)
    {
        anchor = (line, from);
        focus = (line, to);
    }

    public void SelectLine(TerminalLine line) => SelectRange(line, 0, line.Width);

    public void SelectWord(TerminalLine line, int column)
    {
        if (column >= line.Width || IsSeparator(line[column])) return;
        var from = column;
        var to = column + 1;
        while (from > 0 && !IsSeparator(line[from - 1])) from--;
        while (to < line.Width && !IsSeparator(line[to])) to++;
        SelectRange(line, from, to);
    }

    public void SelectAll(TerminalScreen screen)
    {
        anchor = (screen.GetLine(0), 0);
        focus = (screen.GetLine(screen.LineCount - 1), screen.Columns);
    }

    // The selected columns of one line, or null when it is outside.
    public (int From, int To)? GetColumns(TerminalScreen screen, int index)
    {
        if (GetEnds(screen) is not { } ends || index < ends.FirstIndex || index > ends.LastIndex) return null;
        var from = index == ends.FirstIndex ? ends.FirstColumn : 0;
        var to = index == ends.LastIndex ? ends.LastColumn : screen.Columns;
        return from < to ? (from, to) : null;
    }

    public string GetText(TerminalScreen screen)
    {
        if (GetEnds(screen) is not { } ends) return "";
        var text = new StringBuilder();
        for (var index = ends.FirstIndex; index <= ends.LastIndex; index++)
        {
            var line = screen.GetLine(index);
            var columns = GetColumns(screen, index);
            var part = columns is { } range ? line.GetText(range.From, range.To) : "";
            // A line cut by the width of the window continues without a break.
            text.Append(line.IsWrapped && index < ends.LastIndex ? part : part.TrimEnd());
            if (index < ends.LastIndex && !line.IsWrapped) text.Append(Environment.NewLine);
        }
        return text.ToString();
    }

    private (int FirstIndex, int FirstColumn, int LastIndex, int LastColumn)? GetEnds(TerminalScreen screen)
    {
        if (anchor is not { } start || focus is not { } end || IsEmpty) return null;
        var startIndex = screen.IndexOf(start.Line);
        var endIndex = screen.IndexOf(end.Line);
        if (startIndex < 0 || endIndex < 0) return null;
        return startIndex < endIndex || (startIndex == endIndex && start.Column <= end.Column)
            ? (startIndex, start.Column, endIndex, end.Column)
            : (endIndex, end.Column, startIndex, start.Column);
    }

    private static bool IsSeparator(TerminalCell cell) => !cell.IsContinuation && cell.Character < 128 && WordSeparators.Contains((char)cell.Character);
}
