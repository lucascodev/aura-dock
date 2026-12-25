using System.ComponentModel;
using System.IO;
using System.Windows.Media;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Tags;
using AuraDock.Domain.Files;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FileItemViewModel(FileItem item, double normalIconSize, double zoom = FolderZoom.Normal) : INotifyPropertyChanged
{
    private const double NormalRowIconSize = 24;

    private double normalSize = normalIconSize;
    private ImageSource? icon;
    private IReadOnlyList<TagColor> tags = [];
    private long? folderBytes;

    public event PropertyChangedEventHandler? PropertyChanged;

    public FileItem Item { get; private set; } = item;
    // Shortcut extensions are noise for the reader, but renaming must keep them.
    public string HiddenExtension => !Item.IsFolder && Path.GetExtension(Item.Name).ToLowerInvariant() is ".lnk" or ".url" ? Path.GetExtension(Item.Name) : "";
    public string Name => Item.Name[..^HiddenExtension.Length];
    public bool CanChange => !Item.IsLocation && LocationPath.GetParent(Item.FullPath) is { } parent && LocationPath.AcceptsFiles(parent);
    // The title above it, when the folder shows groups.
    public string Group { get; init; } = "";
    public string Detail => Item.Detail;
    // Nothing for a folder that was not calculated.
    public long? Bytes => Item.IsFolder ? folderBytes : Item.Size;
    public string FolderSize => folderBytes is { } bytes ? FileSizeFormatter.Format(bytes) : "";
    public string Note => Detail.Length > 0 ? Detail : FolderSize;
    public string Modified => Item.ModifiedAt == default ? "" : RegionalDisplay.Current.FormatMoment(Item.ModifiedAt);
    public string Size => Item.IsFolder ? FolderSize : FileSizeFormatter.Format(Item.Size);
    public double IconSize { get; private set; } = FolderZoom.GetIconSize(normalIconSize, zoom);
    public double RowIconSize { get; private set; } = FolderZoom.GetIconSize(NormalRowIconSize, zoom);
    public double CellWidth => IconSize + 44;

    // The size in the theme, before the zoom.
    public void SetIconSize(double normal, double zoomValue)
    {
        normalSize = normal;
        SetZoom(zoomValue);
    }

    public void SetZoom(double value)
    {
        IconSize = FolderZoom.GetIconSize(normalSize, value);
        RowIconSize = FolderZoom.GetIconSize(NormalRowIconSize, value);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public void SetFolderBytes(long? bytes)
    {
        if (bytes == folderBytes) return;
        folderBytes = bytes;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    // The same file, with another size or date.
    public void Update(FileItem updated)
    {
        Item = updated;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    public void UpdateFormats()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Modified)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Size)));
    }

    // Kept so that scrolling back does not read the file again.
    public ImageSource? Thumbnail { get; set; }

    public IReadOnlyList<TagColor> Tags
    {
        get => tags;
        set
        {
            tags = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tags)));
        }
    }

    public ImageSource? Icon
    {
        get => icon;
        set
        {
            icon = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Icon)));
        }
    }
}
