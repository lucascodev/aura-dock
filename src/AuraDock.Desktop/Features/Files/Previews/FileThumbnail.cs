using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using AuraDock.Desktop.Features.Files.Browser;

namespace AuraDock.Desktop.Features.Files.Previews;

// The icon of a file, or the picture itself when it is one. Only what is on the screen is read.
internal sealed class FileThumbnail : Image
{
    private const int PixelWidth = 200;
    private const int Simultaneous = 2;
    private static readonly SemaphoreSlim Turns = new(Simultaneous);

    public FileThumbnail() => DataContextChanged += OnItemChanged;

    private async void OnItemChanged(object sender, DependencyPropertyChangedEventArgs arguments)
    {
        if (DataContext is not FileItemViewModel item) return;
        SetBinding(SourceProperty, new Binding(nameof(FileItemViewModel.Icon)));
        if (!PreviewTypes.IsImage(item.Item.FullPath) || !PreviewTypes.CanRead(item.Item)) return;
        item.Thumbnail ??= await LoadAsync(item);
        if (DataContext == item && item.Thumbnail is { } picture) Source = picture;
    }

    // The list may have moved on while this one was waiting.
    private async Task<ImageSource?> LoadAsync(FileItemViewModel item)
    {
        await Turns.WaitAsync();
        try
        {
            return DataContext == item ? await ThumbnailLoader.LoadAsync(item.Item.FullPath, PixelWidth) : null;
        }
        finally
        {
            Turns.Release();
        }
    }
}
