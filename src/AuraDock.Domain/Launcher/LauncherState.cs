namespace AuraDock.Domain.Launcher;

public sealed record LauncherState
{
    public LauncherSort Sort { get; init; } = LauncherSort.Name;
    public Dictionary<string, AppUsage> Usage { get; init; } = [];
    public HashSet<string> Favorites { get; init; } = [];
    public HashSet<string> Hidden { get; init; } = [];
}
