using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Launcher;

namespace AuraDock.UseCases.Shell;

internal static class AppNaming
{
    // The process name of a Store app is already the name people know.
    public static string GetName(AppWindow window, IAppTitleResolver titles) =>
        window.WebApp?.Name ?? (window.IsStoreApp ? window.ProcessName : titles.Resolve(window.ProcessPath));
}
