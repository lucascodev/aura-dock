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
            Icon = GetIcon(item.Kind)
        };
        if (HasOwnIcon(item.Kind)) icons.Load(item.FullPath, fileIconAppearance, artwork => viewModel.Icon = artwork.Image);
        return viewModel;
    }

    // An item that is already on the screen, made with another theme.
    public void Redraw(FileItemViewModel item, double zoom)
    {
        if (!HasOwnIcon(item.Item.Kind)) item.Icon = GetIcon(item.Item.Kind);
        item.SetIconSize(theme.IconSize, zoom);
    }

    private static bool HasOwnIcon(ItemKind kind) => kind is ItemKind.File or ItemKind.Drive;

    private ImageSource? GetIcon(ItemKind kind) => kind switch
    {
        ItemKind.Folder => FolderIcon,
        ItemKind.Server => serverIcon,
        ItemKind.Drive or ItemKind.NetworkDrive => driveIcon,
        ItemKind.Linux => linuxIcon,
        _ => null
    };
}
