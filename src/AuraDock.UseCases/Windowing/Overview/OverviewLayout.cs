using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Overview;

// Places every window side by side as large as they fit, all at the same scale and near where they really are.
public static class OverviewLayout
{
    private const double MaximumScale = 0.8;

    public static IReadOnlyList<ScreenRect> Arrange(IReadOnlyList<ScreenRect> windows, ScreenRect area, double gap, double labelHeight)
    {
        if (windows.Count == 0) return [];
        var best = Enumerable.Range(1, windows.Count)
            .Select(count => CreateRows(windows, count))
            .Select(rows => (Rows: rows, Scale: GetScale(windows, rows, area, gap, labelHeight)))
            .MaxBy(option => option.Scale);
        return Place(windows, best.Rows, best.Scale, area, gap, labelHeight);
    }

    private static List<List<int>> CreateRows(IReadOnlyList<ScreenRect> windows, int count)
    {
        var order = Enumerable.Range(0, windows.Count).OrderBy(index => windows[index].CenterY).ToList();
        var rows = new List<List<int>>();
        for (var row = 0; row < count; row++)
        {
            var start = row * order.Count / count;
            var end = (row + 1) * order.Count / count;
            rows.Add(order[start..end].OrderBy(index => windows[index].CenterX).ToList());
        }
        return rows;
    }

    private static double GetScale(IReadOnlyList<ScreenRect> windows, List<List<int>> rows, ScreenRect area, double gap, double labelHeight)
    {
        var horizontal = rows.Min(row => (area.Width - (gap * (row.Count - 1))) / row.Sum(index => windows[index].Width));
        var vertical = (area.Height - (gap * (rows.Count - 1)) - (labelHeight * rows.Count)) / rows.Sum(row => row.Max(index => windows[index].Height));
        return Math.Clamp(Math.Min(horizontal, vertical), 0.02, MaximumScale);
    }

    private static ScreenRect[] Place(IReadOnlyList<ScreenRect> windows, List<List<int>> rows, double scale, ScreenRect area, double gap, double labelHeight)
    {
        var result = new ScreenRect[windows.Count];
        var heights = rows.Select(row => (row.Max(index => windows[index].Height) * scale) + labelHeight).ToList();
        var top = area.Top + ((area.Height - heights.Sum() - (gap * (rows.Count - 1))) / 2);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var left = area.Left + ((area.Width - (row.Sum(index => windows[index].Width) * scale) - (gap * (row.Count - 1))) / 2);
            foreach (var index in row)
            {
                var width = windows[index].Width * scale;
                var height = windows[index].Height * scale;
                result[index] = new ScreenRect(left, top + ((heights[i] - labelHeight - height) / 2), width, height);
                left += width + gap;
            }
            top += heights[i] + gap;
        }
        return result;
    }
}
