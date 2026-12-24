using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Computer.Display;

// Windows always keeps the main monitor at the origin, and the others around it.
public static class MonitorArrangement
{
    public static IReadOnlyList<DisplayMonitor> MakePrimary(IReadOnlyList<DisplayMonitor> monitors, string device)
    {
        var origin = monitors.First(monitor => monitor.Device == device).Bounds;
        return monitors.Select(monitor => monitor with
        {
            IsPrimary = monitor.Device == device,
            Bounds = monitor.Bounds with { Left = monitor.Bounds.Left - origin.Left, Top = monitor.Bounds.Top - origin.Top }
        }).ToList();
    }

    public static IReadOnlyList<DisplayMonitor> Move(IReadOnlyList<DisplayMonitor> monitors, string device, MonitorSide side)
    {
        var primary = monitors.First(monitor => monitor.IsPrimary).Bounds;
        return monitors.Select(monitor => monitor.Device == device ? monitor with { Bounds = Place(monitor.Bounds, primary, side) } : monitor).ToList();
    }

    public static MonitorSide? FindSide(ScreenRect monitor, ScreenRect primary)
    {
        if (monitor.Right <= primary.Left) return MonitorSide.Left;
        if (monitor.Left >= primary.Right) return MonitorSide.Right;
        if (monitor.Bottom <= primary.Top) return MonitorSide.Above;
        return monitor.Top >= primary.Bottom ? MonitorSide.Below : null;
    }

    private static ScreenRect Place(ScreenRect monitor, ScreenRect primary, MonitorSide side) => side switch
    {
        MonitorSide.Left => monitor with { Left = primary.Left - monitor.Width, Top = primary.Top },
        MonitorSide.Right => monitor with { Left = primary.Right, Top = primary.Top },
        MonitorSide.Above => monitor with { Left = primary.Left, Top = primary.Top - monitor.Height },
        _ => monitor with { Left = primary.Left, Top = primary.Bottom }
    };
}
