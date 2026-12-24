using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Infrastructure.Windowing.Catalog;

public sealed class WindowCatalog : IWindowCatalog
{
    private nint lastExternalWindow;

    public IReadOnlyList<AppWindow> GetOpenWindows()
    {
        var windows = new List<AppWindow>();
        User32.EnumWindows((window, _) =>
        {
            if (WindowInspector.IsAppWindow(window)) windows.Add(WindowInspector.Describe(window));
            return true;
        }, 0);
        return windows;
    }

    public AppWindow? GetActiveWindow()
    {
        var window = User32.GetForegroundWindow();
        // While one of our own popups has focus, the app behind it is still the active one.
        if (window != 0 && (!WindowInspector.IsOwnWindow(window) || WindowInspector.IsAppWindow(window))) lastExternalWindow = window;
        return lastExternalWindow == 0 || !User32.IsWindowVisible(lastExternalWindow) ? null : WindowInspector.Describe(lastExternalWindow);
    }

    public bool Exists(nint handle) => User32.IsWindow(handle);

    public AppWindow Describe(nint handle) => WindowInspector.Describe(handle);

    public void Activate(AppWindow window) => ForegroundWindow.Activate(window.Handle);
}
