using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing;

public interface IWindowCatalog
{
    IReadOnlyList<AppWindow> GetOpenWindows();
    bool Exists(nint handle);
    AppWindow? GetActiveWindow();
    AppWindow Describe(nint handle);
    void Activate(AppWindow window);
}
