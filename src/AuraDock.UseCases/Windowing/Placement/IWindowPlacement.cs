using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Placement;

public interface IWindowPlacement
{
    bool CanResize(nint window);
    bool IsMaximized(nint window);
    bool IsArranged(nint window);
    ScreenRect GetBounds(nint window);
    ScreenRect GetFreeArea(int x, int y);
    void Maximize(nint window);
    void Place(nint window, ScreenRect bounds);
}
