namespace AuraDock.UseCases.Launcher;

public sealed record LauncherGroup(string Title, IReadOnlyList<InstalledApp> Apps);
