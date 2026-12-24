using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;

namespace AuraDock.UseCases.Windowing.Overview;

public sealed class GetOverviewWindows(IWindowCatalog windows)
{
    // From front to back.
    public IReadOnlyList<AppWindow> Execute() => windows.GetOpenWindows()
        .Where(window => AppFilter.IsApp(window) && !window.IsMinimized && window.Bounds is { Width: > 0, Height: > 0 })
        .ToList();
}
