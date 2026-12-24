using AuraDock.UseCases.Launcher;

namespace AuraDock.Desktop.Features.Launcher;

internal sealed record LauncherActions(
    Action<InstalledApp> Open,
    Action<InstalledApp> OpenAsAdministrator,
    Action<InstalledApp> PinToDock,
    Func<InstalledApp, bool> CanPin,
    Action OpenUninstall,
    IReadOnlyList<(string Text, Action Execute)> Power);
