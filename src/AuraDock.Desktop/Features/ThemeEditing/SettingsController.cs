using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Desktop.Features.ThemeEditing.Apps;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Theming;

namespace AuraDock.Desktop.Features.ThemeEditing;

internal sealed class SettingsController(
    IThemeRepository themes,
    StyleSwitcher styles,
    IDockEntryRepository dockEntries,
    IInstalledApps installedApps,
    PinToDock pin,
    DockIconFactory icons,
    IconLoader loader)
{
    private SettingsWindow? window;

    public void Open(SettingsPage page, Action<ShellTheme> preview)
    {
        if (window is null)
        {
            window = new SettingsWindow(new ThemeEditor(themes, styles, preview), new DockItemsEditor(dockEntries, installedApps, pin), icons, loader);
            window.Closed += (_, _) => window = null;
            window.Show();
        }
        if (window.WindowState == System.Windows.WindowState.Minimized) window.WindowState = System.Windows.WindowState.Normal;
        window.ShowPage(page);
        window.Activate();
    }
}
