using AuraDock.Domain.Theming.Launcher;

namespace AuraDock.Domain.Theming;

public sealed record ShortcutTheme
{
    public bool Launcher { get; init; } = true;
    public LauncherTarget WindowsKeyOpens { get; init; } = LauncherTarget.Apps;
    public bool Files { get; init; } = true;
    public bool Settings { get; init; } = true;
    public bool QuickSettings { get; init; } = true;
    public bool Notifications { get; init; } = true;
    public bool Search { get; init; } = true;
    public bool TaskManager { get; init; } = true;
}
