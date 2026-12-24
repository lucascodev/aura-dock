namespace AuraDock.Domain.Theming.Launcher;

public sealed record LauncherTheme
{
    public bool Enabled { get; init; } = true;
    public LauncherLayout Layout { get; init; } = LauncherLayout.Panel;
    public int Columns { get; init; } = 5;
    public double IconSize { get; init; } = 60;
    public double Blur { get; init; } = 60;
    public bool ShowSearch { get; init; } = true;
    public bool ShowPower { get; init; } = true;
}
