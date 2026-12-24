using AuraDock.Domain.Theming.Presets;
using AuraDock.Domain.Theming;

namespace AuraDock.UseCases.Theming;

public sealed class StyleSwitcher(IStyleRepository styles)
{
    public ShellTheme Switch(ShellTheme current, ShellStyle style)
    {
        if (current.Style == style) return current;
        styles.Save(current);
        return KeepPersonalChoices(styles.Load(style) ?? ThemePresets.Get(style)[0].Theme, current);
    }

    // Lists of apps, favorites and the desktop belong to the person, not to the look.
    private static ShellTheme KeepPersonalChoices(ShellTheme next, ShellTheme current) => next with
    {
        TopBar = next.TopBar with { HiddenTrayApps = current.TopBar.HiddenTrayApps },
        Header = next.Header with { ExcludedApps = current.Header.ExcludedApps, UnpinnedApps = current.Header.UnpinnedApps },
        Files = next.Files with { Favorites = current.Files.Favorites, ShowHidden = current.Files.ShowHidden, ShowTransfers = current.Files.ShowTransfers },
        Shortcuts = current.Shortcuts with { WindowsKeyOpens = next.Shortcuts.WindowsKeyOpens },
        Desktop = current.Desktop,
        Snap = current.Snap
    };
}
