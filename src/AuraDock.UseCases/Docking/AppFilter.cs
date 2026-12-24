using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Docking;

internal static class AppFilter
{
    private static readonly HashSet<string> SystemProcesses = new(StringComparer.OrdinalIgnoreCase)
        { "TextInputHost", "CredentialUIBroker", "ShellExperienceHost", "SearchHost", "StartMenuExperienceHost", "LockApp", "ApplicationFrameHost" };

    public static bool IsApp(AppWindow window) =>
        !window.IsOverlay && window.ProcessPath.Length > 0 && !SystemProcesses.Contains(window.ProcessName);
}
