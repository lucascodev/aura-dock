using AuraDock.Domain.DesktopArea.Grid;

namespace AuraDock.Domain.DesktopArea.Widgets;

public static class WidgetLayout
{
    private const double Margin = 24;
    private const double Gap = 16;
    private const double SnapStep = 8;

    public static (double Width, double Height) GetSize(WidgetKind kind) => kind switch
    {
        WidgetKind.Calendar => (284, 326),
        WidgetKind.Machine => (284, 190),
        WidgetKind.Music => (284, 104),
        _ => (284, 210)
    };

    // Several notes make sense, but two calendars would only repeat each other.
    public static bool AllowsMany(WidgetKind kind) => kind == WidgetKind.Note;

    public static IReadOnlyList<WidgetPlacement> CreateDefault(double width, double height, DesktopSide iconSide) =>
        Enum.GetValues<WidgetKind>().Aggregate((IReadOnlyList<WidgetPlacement>)[], (widgets, kind) => Add(widgets, kind, width, height, iconSide));

    public static IReadOnlyList<WidgetPlacement> Add(IReadOnlyList<WidgetPlacement> widgets, WidgetKind kind, double width, double height, DesktopSide iconSide)
    {
        var (left, top) = FindFreeSpot(widgets, kind, width, height, iconSide);
        return [.. widgets, new WidgetPlacement(Guid.NewGuid().ToString("N"), kind, left, top)];
    }

    public static WidgetPlacement Move(WidgetPlacement widget, double left, double top, double width, double height)
    {
        var size = GetSize(widget.Kind);
        return widget with
        {
            Left = Math.Clamp(Snap(left), 0, Math.Max(0, width - size.Width)),
            Top = Math.Clamp(Snap(top), 0, Math.Max(0, height - size.Height))
        };
    }

    // Widgets start on the side opposite to the icons.
    private static (double Left, double Top) FindFreeSpot(IReadOnlyList<WidgetPlacement> widgets, WidgetKind kind, double width, double height, DesktopSide iconSide)
    {
        var size = GetSize(kind);
        for (var offset = Margin; offset + size.Width <= width; offset += SnapStep)
        {
            var left = iconSide == DesktopSide.Right ? offset : width - offset - size.Width;
            for (var top = Margin; top + size.Height <= height; top += SnapStep)
            {
                if (!widgets.Any(widget => Overlaps(widget, left, top, size))) return (left, top);
            }
        }
        return (Margin, Margin);
    }

    private static bool Overlaps(WidgetPlacement widget, double left, double top, (double Width, double Height) size)
    {
        var other = GetSize(widget.Kind);
        return left < widget.Left + other.Width + Gap && widget.Left < left + size.Width + Gap
            && top < widget.Top + other.Height + Gap && widget.Top < top + size.Height + Gap;
    }

    private static double Snap(double value) => Math.Round(value / SnapStep) * SnapStep;
}
