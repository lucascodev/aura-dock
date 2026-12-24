namespace AuraDock.Domain.Theming.Input;

public sealed record MouseTheme
{
    public DockWheel DockWheel { get; init; } = DockWheel.None;
    public DockMiddleClick MiddleClick { get; init; } = DockMiddleClick.None;
    // A click on the icon of the window in use puts it away.
    public bool ClickMinimizes { get; init; }
    // Over the sound of the bar, the wheel changes the volume and the middle button mutes.
    public bool WheelChangesVolume { get; init; }
}
