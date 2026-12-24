using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Overview;

public sealed record WindowTile(nint Handle, ScreenRect Bounds);
