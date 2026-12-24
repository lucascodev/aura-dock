using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Windowing.Surfaces;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

public sealed class WindowLayers : IWindowLayers
{
    public void Pin(AppWindow window) => OverlayWindow.RaiseToTop(window.Handle);

    public bool Unpin(AppWindow window) => OverlayWindow.LeaveTop(window.Handle);
}
