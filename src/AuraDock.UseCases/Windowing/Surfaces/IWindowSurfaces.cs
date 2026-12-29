using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Surfaces;

// Place, order and look of the windows of Aura Dock itself, among the windows of the other apps.
public interface IWindowSurfaces
{
    void ApplyGlass(nint window, bool isDark);
    void MakeTransparent(nint window);
    void DisableActivation(nint window);
    void HideFromSwitcher(nint window);
    void MoveTo(nint window, int left, int top);
    // Does nothing when the window is already there.
    void Place(nint window, ScreenRect bounds);
    void PlaceUnder(nint window, nint other, ScreenRect bounds);
    void OrderAbove(nint window, nint other);
    void KeepAbove(nint window, nint other);
    void RaiseToTop(nint window);
    void Identify(nint window, OwnApp app);
}
