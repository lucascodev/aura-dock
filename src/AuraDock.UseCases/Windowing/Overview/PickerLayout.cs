using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Overview;

// Equal cells in rows, each with a window centered inside it at the largest size that fits.
public sealed record PickerLayout(double Width, double Height, IReadOnlyList<ScreenRect> Places)
{
    private const double CellWidth = 260;
    private const double CellHeight = 160;
    private const double Gap = 26;
    private const double LabelHeight = 40;
    private const double Padding = 22;

    public static PickerLayout Create(IReadOnlyList<ScreenRect> windows, double availableWidth, bool isColumn)
    {
        var fitting = Math.Max(1, (int)((availableWidth - (2 * Padding) + Gap) / (CellWidth + Gap)));
        var columns = Math.Min(windows.Count, isColumn ? Math.Max(1, (int)Math.Ceiling(windows.Count / 4.0)) : fitting);
        var rows = (int)Math.Ceiling((double)windows.Count / columns);
        var places = windows.Select((window, index) => Fit(
            window,
            Padding + (index % columns * (CellWidth + Gap)),
            Padding + (index / columns * (CellHeight + LabelHeight + Gap)))).ToList();
        return new PickerLayout(
            (2 * Padding) + (columns * CellWidth) + ((columns - 1) * Gap),
            (2 * Padding) + (rows * (CellHeight + LabelHeight)) + ((rows - 1) * Gap),
            places);
    }

    private static ScreenRect Fit(ScreenRect window, double left, double top)
    {
        var scale = Math.Min(CellWidth / window.Width, CellHeight / window.Height);
        var width = window.Width * scale;
        var height = window.Height * scale;
        return new ScreenRect(left + ((CellWidth - width) / 2), top + ((CellHeight - height) / 2), width, height);
    }
}
