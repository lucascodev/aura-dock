using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing;

public interface IWindowCommands
{
    void Bring(AppWindow window);
    void Minimize(AppWindow window);
    void ToggleMaximize(AppWindow window);
    void SnapLeft(AppWindow window);
    void SnapRight(AppWindow window);
    void Close(AppWindow window);
}
