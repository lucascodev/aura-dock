using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Placement;

public interface IWindowLayers
{
    void Pin(AppWindow window);
    bool Unpin(AppWindow window);
}
