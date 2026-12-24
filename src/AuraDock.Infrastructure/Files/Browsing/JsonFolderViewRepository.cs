using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Infrastructure.Files.Browsing;

// Apart from the theme, because saving the theme draws the whole shell again.
public sealed class JsonFolderViewRepository(ConfigurationFolder folder) : IFolderViewRepository
{
    private readonly JsonStore store = new(folder, folder.FolderViewFile);

    public FolderViewSettings Load()
    {
        var settings = store.Read<FolderViewSettings>() ?? new FolderViewSettings();
        return settings with
        {
            Zoom = Math.Clamp(settings.Zoom, FolderZoom.Smallest, FolderZoom.Largest),
            InformationWidth = ClampPanel(settings.InformationWidth),
            TerminalHeight = ClampPanel(settings.TerminalHeight)
        };
    }

    public void Save(FolderViewSettings settings) => store.Write(settings);

    private static double ClampPanel(double size) => Math.Clamp(size, FolderViewSettings.SmallestPanel, FolderViewSettings.LargestPanel);
}
