using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing;

// The first time puts every window away, and the next one brings back the same windows.
public sealed class ShowDesktop(IWindowCatalog windows, IWindowCommands commands)
{
    private IReadOnlyList<nint> hidden = [];

    public void Toggle()
    {
        var open = windows.GetOpenWindows().Where(window => !window.IsOverlay).ToList();
        var visible = open.Where(window => !window.IsMinimized).ToList();
        if (visible.Count == 0)
        {
            BringBack(open);
            return;
        }
        hidden = visible.Select(window => window.Handle).ToList();
        foreach (var window in visible) commands.Minimize(window);
    }

    // The one in front comes last, to be in front again.
    private void BringBack(IReadOnlyList<AppWindow> open)
    {
        foreach (var handle in hidden.Reverse())
        {
            if (open.FirstOrDefault(window => window.Handle == handle) is { } window) windows.Activate(window);
        }
        hidden = [];
    }
}
