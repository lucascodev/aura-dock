using AuraDock.Desktop.Features.Tasks;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Computer.Connectivity;
using AuraDock.Infrastructure.Computer.Display;
using AuraDock.Infrastructure.Computer.Machine;
using AuraDock.Infrastructure.Computer.Region;
using AuraDock.Infrastructure.Computer.Sound;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.Infrastructure.Files.Transfer;
using AuraDock.Infrastructure.Launcher;
using AuraDock.Infrastructure.Shell;
using AuraDock.Infrastructure.Tasks;
using AuraDock.Infrastructure.Wallpapers;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.Infrastructure.Windowing.Previews;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Composition;

// What several parts of the app share. Each one exists once.
internal sealed class CoreServices(ConfigurationFolder folder)
{
    public ConfigurationFolder Folder { get; } = folder;
    public LaunchFocus LaunchFocus { get; } = new();
    public WindowThumbnails Thumbnails { get; } = new();
    public SystemActions System { get; } = new();
    public ShellPanels Panels { get; } = new();
    public WindowCatalog Windows { get; } = new();
    public StartAppCatalog StartApps { get; } = new();
    public AppTitleResolver Titles { get; } = new();
    public RecycleBin Trash { get; } = new();
    public NetworkMonitor Network { get; } = new();
    public NetworkNeighborhood Neighborhood { get; } = new();
    public MachineInformationSource Machine { get; } = new();
    public WallpaperControl Wallpaper { get; } = new();
    public RegionalFormats Region { get; } = new();
    public FileTransfer Transfer { get; } = new();
    public VolumeControl Volume { get; } = new();
    public MonitorBrightness Brightness { get; } = new();
    public RadioControl Radios { get; } = new();

    // The rates are measured between two readings, so each reader needs its own.
    public static MachineLoadSources CreateLoadSources() => new(new SystemLoadSource(), new GraphicsLoadSource(), new NetworkRateSource());
}
