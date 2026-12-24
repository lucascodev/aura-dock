namespace AuraDock.Domain.DesktopArea.Grid;

public static class DesktopLayout
{
    public static IReadOnlyDictionary<string, GridCell> Flow(DesktopGrid grid, IReadOnlyList<string> keys) =>
        keys.Select((key, index) => (key, Cell: grid.GetCell(index))).ToDictionary(entry => entry.key, entry => entry.Cell);

    // Known items keep their place, and new ones take the first free cell.
    public static IReadOnlyDictionary<string, GridCell> Restore(DesktopGrid grid, IReadOnlyList<string> keys, IReadOnlyDictionary<string, GridCell> saved)
    {
        var cells = new Dictionary<string, GridCell>();
        var taken = new HashSet<GridCell>();
        foreach (var key in keys)
        {
            // A smaller screen can leave a saved cell outside the grid.
            if (saved.TryGetValue(key, out var cell) && cell == grid.Clamp(cell) && taken.Add(cell)) cells[key] = cell;
        }

        var next = 0;
        foreach (var key in keys.Where(key => !cells.ContainsKey(key)))
        {
            while (!taken.Add(grid.GetCell(next))) next++;
            cells[key] = grid.GetCell(next);
        }
        return cells;
    }

    public static IReadOnlyDictionary<string, GridCell> Move(DesktopGrid grid, IReadOnlyDictionary<string, GridCell> current, IReadOnlyDictionary<string, GridCell> targets)
    {
        var cells = current.Where(entry => !targets.ContainsKey(entry.Key)).ToDictionary();
        var taken = cells.Values.ToHashSet();
        foreach (var (key, target) in targets)
        {
            var cell = FindNearest(grid, grid.Clamp(target), taken) ?? current[key];
            taken.Add(cell);
            cells[key] = cell;
        }
        return cells;
    }

    private static GridCell? FindNearest(DesktopGrid grid, GridCell target, HashSet<GridCell> taken)
    {
        var free = from column in Enumerable.Range(0, grid.Columns)
                   from row in Enumerable.Range(0, grid.Rows)
                   let cell = new GridCell(column, row)
                   where !taken.Contains(cell)
                   orderby Math.Pow(column - target.Column, 2) + Math.Pow(row - target.Row, 2)
                   select (GridCell?)cell;
        return free.FirstOrDefault();
    }
}
