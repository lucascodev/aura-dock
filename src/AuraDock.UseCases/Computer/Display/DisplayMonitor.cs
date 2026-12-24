using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Computer.Display;

public sealed record DisplayMonitor(string Device, string Name, ScreenRect Bounds, bool IsPrimary)
{
    // Null when the monitor does not accept HDR.
    public bool? UsesHdr { get; init; }
}
