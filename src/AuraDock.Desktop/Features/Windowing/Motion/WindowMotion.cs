using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Features.Windowing.Motion;

internal sealed record WindowMotion(nint Window, double DurationMs, Func<double, ScreenRect> GetBounds)
{
    // When present, a picture taken before is used instead of the live copy of Windows, which comes without our buttons.
    public PictureMotion? Picture { get; init; }

    public Func<double, double> GetOpacity { get; init; } = _ => 1;

    // Runs once the copy is on screen and hides the real window, before it starts moving.
    public Action? Started { get; init; }

    // The motion waits on its first frame until this returns true.
    public Func<bool> IsReady { get; init; } = () => true;

    // Runs on the last frame, which stays visible while the real window repaints underneath.
    public Action? Arrived { get; init; }
}
