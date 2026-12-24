using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Infrastructure.Windowing.Previews;

public sealed class WindowThumbnails : IWindowThumbnails
{
    public IWindowThumbnail? TryCreate(nint stage, nint window) => WindowThumbnail.TryCreate(stage, window);
}
