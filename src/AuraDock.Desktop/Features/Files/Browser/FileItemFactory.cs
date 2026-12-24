using System.Windows.Media;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Domain.Files;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Icons;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FileItemFactory(IconLoader icons, FileTags tags, FilesTheme theme)
{
    private readonly AppearanceTheme fileIconAppearance = new() { IconStyle = IconStyle.Original };
    private readonly ImageSource serverIcon = GlyphArtwork.Create("\uE977", theme.FolderColor);
    private readonly ImageSource driveIcon = GlyphArtwork.Create("\uEDA2", theme.FolderColor);
    private readonly ImageSource linuxIcon = GlyphArtwork.Create("\uE756", theme.FolderColor);

    public ImageSource FolderIcon { get; } = FolderArtwork.Create(theme.FolderColor);

    public FileItemViewModel Create(FileItem item, string group, double zoom)
    {
        var viewModel = new FileItemViewModel(item, theme.IconSize, zoom)
        {
            Group = group,
            Tags = tags.Get(item.FullPath),
            Icon = item.Kind switch
            {
                ItemKind.Folder => FolderIcon,
                ItemKind.Server => serverIcon,
                ItemKind.Drive or ItemKind.NetworkDrive => driveIcon,
                ItemKind.Linux => linuxIcon,
                _ => null
            }
        };
        if (item.Kind is ItemKind.File or ItemKind.Drive) icons.Load(item.FullPath, fileIconAppearance, artwork => viewModel.Icon = artwork.Image);
        return viewModel;
    }
}
