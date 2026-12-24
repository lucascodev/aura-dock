using System.Windows;
using System.Windows.Media;
using AuraDock.Domain.Terminal.Cells;
using AuraDock.Domain.Terminal.Screen;
using AuraDock.UseCases.Terminal.Options;

namespace AuraDock.Desktop.Features.Terminal.Painting;

// Each row is a drawing of its own, and only the rows that changed are drawn again.
internal sealed class TerminalSurface : FrameworkElement
{
    private const double InactiveCursorThickness = 1;
    private const double BarWidth = 2;

    private readonly VisualCollection visuals;
    private readonly List<(DrawingVisual Visual, TerminalLine? Line, int Version, RowDecoration? Decoration)> rows = [];
    private readonly DrawingVisual cursor = new();
    private RowPainter painter;
    private TerminalPalette palette;

    public TerminalSurface(TerminalFont font, TerminalScheme scheme)
    {
        visuals = new VisualCollection(this) { cursor };
        Font = font;
        palette = new TerminalPalette(scheme);
        painter = new RowPainter(font, palette);
        ClipToBounds = true;
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.Grayscale);
    }

    public TerminalFont Font { get; private set; }

    protected override int VisualChildrenCount => visuals.Count;

    public void Apply(TerminalFont font, TerminalScheme scheme)
    {
        Font = font;
        palette = new TerminalPalette(scheme);
        painter = new RowPainter(font, palette);
        foreach (var row in rows) visuals.Remove(row.Visual);
        rows.Clear();
    }

    public (int Columns, int Rows) GetGrid(Size size) =>
        (Math.Max(2, (int)((size.Width - RowPainter.Gutter - 4) / Font.CellWidth)), Math.Max(1, (int)(size.Height / Font.CellHeight)));

    // Positions beyond the text stick to its closest edge.
    public (int Row, int Column) GetCell(Point point, TerminalScreen screen, bool roundsColumn = false)
    {
        var column = (point.X - RowPainter.Gutter) / Font.CellWidth;
        return (Math.Clamp((int)(point.Y / Font.CellHeight), 0, screen.Rows - 1), Math.Clamp((int)(roundsColumn ? Math.Round(column) : Math.Floor(column)), 0, roundsColumn ? screen.Columns : screen.Columns - 1));
    }

    public void Show(TerminalScreen screen, int firstLine, Func<TerminalLine, int, RowDecoration> decorate)
    {
        while (rows.Count < screen.Rows)
        {
            var visual = new DrawingVisual { Offset = new Vector(0, rows.Count * Font.CellHeight) };
            visuals.Insert(rows.Count, visual);
            rows.Add((visual, null, 0, null));
        }
        while (rows.Count > screen.Rows)
        {
            visuals.Remove(rows[^1].Visual);
            rows.RemoveAt(rows.Count - 1);
        }

        for (var row = 0; row < rows.Count; row++)
        {
            var line = screen.GetLine(firstLine + row);
            var decoration = decorate(line, firstLine + row);
            var current = rows[row];
            if (current.Line == line && current.Version == line.Version && decoration == current.Decoration) continue;
            using (var context = current.Visual.RenderOpen()) painter.Paint(context, line, decoration);
            rows[row] = (current.Visual, line, line.Version, decoration);
        }
    }

    public void ShowCursor(TerminalScreen screen, int row, CursorShape shape, bool isVisible, bool isActive)
    {
        using var context = cursor.RenderOpen();
        if (!isVisible || row < 0 || row >= screen.Rows) return;
        var cell = screen.CursorLine[screen.CursorColumn];
        var area = painter.GetArea(screen.CursorColumn, screen.CursorColumn + 1);
        cursor.Offset = new Vector(0, row * Font.CellHeight);
        if (!isActive)
        {
            area.Inflate(-InactiveCursorThickness / 2, -InactiveCursorThickness / 2);
            context.DrawRectangle(null, new Pen(palette.Cursor, InactiveCursorThickness), area);
            return;
        }
        switch (shape)
        {
            case CursorShape.Bar: context.DrawRectangle(palette.Cursor, null, new Rect(area.X, area.Y, BarWidth, area.Height)); break;
            case CursorShape.Underline: context.DrawRectangle(palette.Cursor, null, new Rect(area.X, area.Bottom - BarWidth, area.Width, BarWidth)); break;
            default:
                context.DrawRectangle(palette.Cursor, null, area);
                painter.PaintCharacter(context, cell, screen.CursorColumn, palette.CursorText);
                break;
        }
    }

    protected override Visual GetVisualChild(int index) => visuals[index];

    // Without a background of its own the empty areas would not receive the mouse.
    protected override void OnRender(DrawingContext drawingContext) => drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
}
