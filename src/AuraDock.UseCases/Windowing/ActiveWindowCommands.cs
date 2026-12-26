using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing;

// Aura Dock has many apps in a single process, so its own windows answer only for themselves.
public sealed class ActiveWindowCommands(IWindowCatalog windows, IWindowCommands commands, string ownProcess)
{
    public void Minimize() => ForActive(commands.Minimize);

    public void ToggleMaximize() => ForActive(commands.ToggleMaximize);

    public void HideApp() => ForApp(window =>
    {
        if (!window.IsMinimized) commands.Minimize(window);
    });

    public void QuitApp() => ForApp(commands.Close);

    private void ForActive(Action<AppWindow> execute)
    {
        if (FindActive() is { } active) execute(active);
    }

    private void ForApp(Action<AppWindow> execute)
    {
        if (FindActive() is not { } active) return;
        var isOwn = active.ProcessName.Equals(ownProcess, StringComparison.OrdinalIgnoreCase);
        foreach (var window in GetWindows().Where(window => isOwn ? window.Handle == active.Handle : window.IsSameApp(active))) execute(window);
    }

    // The desktop and the bars can also be active, and are not windows of an app.
    private AppWindow? FindActive()
    {
        var active = windows.GetActiveWindow();
        return active is null ? null : GetWindows().FirstOrDefault(window => window.Handle == active.Handle);
    }

    private List<AppWindow> GetWindows() => windows.GetOpenWindows().Where(window => !window.IsOverlay).ToList();
}
