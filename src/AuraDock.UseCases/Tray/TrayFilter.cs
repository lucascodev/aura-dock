using AuraDock.Domain.Theming.TopBar;

namespace AuraDock.UseCases.Tray;

public static class TrayFilter
{
    // The bar has a button for the network and the sound, and the ones of Windows would repeat it.
    public static IReadOnlyList<TrayIcon> GetShown(IReadOnlyList<TrayIcon> icons, TopBarTheme bar)
    {
        if (!bar.ShowTray) return [];
        return icons
            .Where(icon => !bar.HiddenTrayApps.Contains(icon.ProcessName, StringComparer.OrdinalIgnoreCase))
            .Where(icon => !(bar.ShowNetworkAndSound && icon.IsNetworkOrSound))
            .ToList();
    }
}
