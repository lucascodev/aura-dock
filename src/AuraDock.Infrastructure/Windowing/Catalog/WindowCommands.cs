using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Shortcuts;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Infrastructure.Windowing.Catalog;

public sealed class WindowCommands : IWindowCommands
{
    private const byte LeftArrow = 0x25;
    private const byte RightArrow = 0x27;

    public void Bring(AppWindow window) => ForegroundWindow.Activate(window.Handle);

    public void Minimize(AppWindow window) => User32.ShowWindowAsync(window.Handle, User32.MinimizeCommand);

    public void ToggleMaximize(AppWindow window) =>
        User32.ShowWindowAsync(window.Handle, User32.IsZoomed(window.Handle) ? User32.RestoreCommand : User32.MaximizeCommand);

    public void SnapLeft(AppWindow window) => Snap(window, LeftArrow);

    public void SnapRight(AppWindow window) => Snap(window, RightArrow);

    public void Close(AppWindow window) => User32.PostMessageW(window.Handle, User32.CloseMessage, 0, 0);

    private static void Snap(AppWindow window, byte arrow)
    {
        ForegroundWindow.Activate(window.Handle);
        KeyboardShortcut.PressArrowWithWindows(arrow);
    }
}
