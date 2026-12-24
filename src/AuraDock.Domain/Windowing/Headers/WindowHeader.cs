namespace AuraDock.Domain.Windowing.Headers;

public sealed record WindowHeader(nint Handle, uint ProcessId, string ProcessName, string Title, ScreenRect Bounds)
{
    public HeaderCoverage Coverage { get; init; }
    public double ButtonSpacing { get; init; }
    public bool IsActive { get; init; }
    public bool IsEnabled { get; init; }
    public bool IsMaximized { get; init; }
    public bool HasRoundedCorners { get; init; }
    public bool CanResize { get; init; }
    public bool CanClose { get; init; }
    public bool CanMinimize { get; init; }
    public bool CanMaximize { get; init; }
}
