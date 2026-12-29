using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Docking;
using AuraDock.Desktop.Features.ThemeEditing.Apps;
using AuraDock.Desktop.Features.Windowing.Motion;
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
    IconLoader loader,
    WindowMotionController motion)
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
        window.ShowPage(page);
        motion.Bring(window);
    }
}
