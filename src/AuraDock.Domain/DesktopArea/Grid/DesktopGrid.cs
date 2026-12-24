namespace AuraDock.Domain.DesktopArea.Grid;

// Columns are counted from the side where the icons start.
public sealed record DesktopGrid(double Width, double Height, double CellWidth, double CellHeight, DesktopSide Side)
{
    public int Columns => Math.Max(1, (int)(Width / CellWidth));
    public int Rows => Math.Max(1, (int)(Height / CellHeight));

    public (double Left, double Top) GetPosition(GridCell cell) =>
        (Side == DesktopSide.Right ? Width - ((cell.Column + 1) * CellWidth) : cell.Column * CellWidth, cell.Row * CellHeight);

    public GridCell FindCell(double left, double top)
    {
        var distance = Side == DesktopSide.Right ? Width - CellWidth - left : left;
        return Clamp(new GridCell((int)Math.Round(distance / CellWidth), (int)Math.Round(top / CellHeight)));
    }

    public GridCell Clamp(GridCell cell) => new(Math.Clamp(cell.Column, 0, Columns - 1), Math.Clamp(cell.Row, 0, Rows - 1));

    public GridCell GetCell(int index) => new(index / Rows, index % Rows);
}
