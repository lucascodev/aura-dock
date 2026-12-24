using AuraDock.Domain.Launcher;

namespace AuraDock.UseCases.Launcher;

public sealed record LauncherFilter(LauncherFilterKind Kind, AppCategory? Category = null)
{
    public static LauncherFilter All { get; } = new(LauncherFilterKind.All);
}
