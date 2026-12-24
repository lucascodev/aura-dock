using System.Text;

namespace AuraDock.Domain.Terminal.Cells;

public sealed class TerminalLine
{
    private TerminalCell[] cells;

    public TerminalLine(int width, CellStyle style)
    {
        cells = new TerminalCell[width];
        Array.Fill(cells, TerminalCell.Blank(style));
    }

    public int Width => cells.Length;

    // Goes up on every change, so only what changed is drawn again.
    public int Version { get; private set; }

    // The text continues on the next line only because the window was not wide enough.
    public bool IsWrapped { get; set; }

    public TerminalCell this[int column]
    {
        get => cells[column];
        set
        {
            cells[column] = value;
            Version++;
        }
    }

    public void Fill(int from, int to, CellStyle style)
    {
        from = Math.Max(0, from);
        to = Math.Min(cells.Length, to);
        if (from >= to) return;
        Array.Fill(cells, TerminalCell.Blank(style), from, to - from);
        Version++;
    }

    public void InsertBlanks(int column, int count, CellStyle style)
    {
        count = Math.Min(count, cells.Length - column);
        Array.Copy(cells, column, cells, column + count, cells.Length - column - count);
        Fill(column, column + count, style);
    }

    public void Delete(int column, int count, CellStyle style)
    {
        count = Math.Min(count, cells.Length - column);
        Array.Copy(cells, column + count, cells, column, cells.Length - column - count);
        Fill(cells.Length - count, cells.Length, style);
    }

    public void Resize(int width)
    {
        if (width == cells.Length) return;
        var previous = cells.Length;
        Array.Resize(ref cells, width);
        if (width > previous) Array.Fill(cells, TerminalCell.Blank(CellStyle.Default), previous, width - previous);
        Version++;
    }

    public string GetText(int from = 0, int to = int.MaxValue)
    {
        var text = new StringBuilder();
        for (var column = Math.Max(0, from); column < Math.Min(to, cells.Length); column++)
        {
            if (cells[column].IsContinuation) continue;
            text.Append(char.ConvertFromUtf32(cells[column].Character));
        }
        return text.ToString();
    }

    public bool IsBlank => cells.All(cell => cell.Character == ' ' && cell.Style.Background.IsDefault);
}
