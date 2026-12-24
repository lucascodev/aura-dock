using AuraDock.Domain.Theming.Docking;

namespace AuraDock.Domain.Theming.Windowing;

public sealed record AnimationTheme
{
    public LaunchAnimation Launch { get; init; } = LaunchAnimation.Bounce;
    public double BounceHeight { get; init; } = 22;
    public int Repetitions { get; init; } = 3;
    public int RepetitionDurationMs { get; init; } = 560;
    public int MagnifySmoothingMs { get; init; }
    public MinimizeAnimation Minimize { get; init; } = MinimizeAnimation.Genie;
    public int MinimizeDurationMs { get; init; } = 450;
    public bool AnimateZoom { get; init; } = true;
    public int ZoomDurationMs { get; init; } = 240;
}
