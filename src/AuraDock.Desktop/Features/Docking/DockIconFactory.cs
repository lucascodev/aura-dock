using System.Windows;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Docking;

internal sealed class DockIconFactory(IconArtworkSource artworks, ITrash trash, WindowPreviews previews)
{
    private const int PixelSize = 256;

    public FrameworkElement Create(DockEntry entry, ShellTheme theme) => entry.Kind switch
    {
        DockEntryKind.StartMenu => IconTileFactory.CreateLauncher(theme),
        DockEntryKind.RecycleBin => IconTileFactory.CreateTrash(trash.GetSummary().IsEmpty),
        DockEntryKind.Settings => IconTileFactory.CreateSettings(theme),
        DockEntryKind.Terminal => IconTileFactory.CreateTerminal(theme),
        DockEntryKind.Files => IconTileFactory.CreateFiles(theme),
        DockEntryKind.MinimizedWindow => new MinimizedWindowIcon(CreateOwner(entry, theme), previews.Find(entry.Window)),
        _ => CreateApp(entry, theme)
    };

    // The program file of Aura Dock has no icon of its own.
    private FrameworkElement CreateOwner(DockEntry entry, ShellTheme theme) =>
        entry.Target.Equals(Environment.ProcessPath, StringComparison.OrdinalIgnoreCase) ? IconTileFactory.CreateFiles(theme) : CreateApp(entry, theme);

    private FrameworkElement CreateApp(DockEntry entry, ShellTheme theme) =>
        IconTileFactory.Create(artworks.LoadCached(entry.Target, theme.Appearance, PixelSize), theme, entry.HasTile);
}
