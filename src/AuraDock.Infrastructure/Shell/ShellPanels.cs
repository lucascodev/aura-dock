using AuraDock.Infrastructure.Shortcuts;
using AuraDock.UseCases.Shell;

namespace AuraDock.Infrastructure.Shell;

public sealed class ShellPanels : IShellPanels
{
    public void OpenStartMenu() => KeyboardShortcut.PressWindowsKey();
    public void OpenSearch() => KeyboardShortcut.PressWithWindows('S');
    public void OpenQuickSettings() => KeyboardShortcut.PressWithWindows('A');
    public void OpenNotifications() => KeyboardShortcut.PressWithWindows('N');
}
