using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Surfaces;

namespace AuraDock.Infrastructure.Windowing.Surfaces;

public sealed class WindowSurfaces : IWindowSurfaces
{
    public void ApplyGlass(nint window, bool isDark) => GlassFrame.Apply(window, isDark);
    public void MakeTransparent(nint window) => OverlayWindow.MakeTransparent(window);
    public void DisableActivation(nint window) => OverlayWindow.DisableActivation(window);
    public void HideFromSwitcher(nint window) => OverlayWindow.HideFromSwitcher(window);
    public void MoveTo(nint window, int left, int top) => OverlayWindow.MoveTo(window, left, top);
    public void Place(nint window, ScreenRect bounds) => OverlayWindow.Place(window, bounds);
    public void PlaceUnder(nint window, nint other, ScreenRect bounds) => OverlayWindow.PlaceUnder(window, other, bounds);
    public void OrderAbove(nint window, nint other) => OverlayWindow.OrderAbove(window, other);
    public void KeepAbove(nint window, nint other) => OverlayWindow.KeepAbove(window, other);
    public void RaiseToTop(nint window) => OverlayWindow.RaiseToTop(window);
    public void Identify(nint window, OwnApp app) => OwnWindowMark.Set(window, app);
}
