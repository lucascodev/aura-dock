using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

// One file as large as the space allows, with its name below.
internal sealed class LargePreview : DockPanel
{
    private const int ImageWidth = 1600;
    private const int TextLength = 6000;
    private const double IconSize = 128;

    private readonly PreviewReader previews;
    private readonly DelayedRead reading = new();
    private readonly TextBlock name = new() { FontSize = 15, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock details = new() { FontSize = 12, Opacity = 0.65, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 3, 0, 0) };
    private readonly ContentControl picture = new() { Focusable = false, HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private FileItemViewModel? shown;

    public LargePreview(IFileTools tools)
    {
        previews = new PreviewReader(tools);
        Margin = new Thickness(20, 18, 20, 12);
        var caption = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };
        caption.Children.Add(name);
        caption.Children.Add(details);
        SetDock(caption, System.Windows.Controls.Dock.Bottom);
        Children.Add(caption);
        Children.Add(picture);
    }

    public void Show(FileItemViewModel item)
    {
        if (shown?.Item == item.Item) return;
        Clear();
        shown = item;
        name.Text = item.Name;
        details.Text = string.Join("  ·  ", new[] { item.Size, item.Modified }.Where(text => text.Length > 0));
        picture.Content = CreateIcon(item);
        if (PreviewTypes.CanRead(item.Item)) reading.Start(cancelled => ReadAsync(item, cancelled));
    }

    public void Clear()
    {
        reading.Cancel();
        shown = null;
        picture.Content = null;
        name.Text = "";
        details.Text = "";
    }

    private async Task ReadAsync(FileItemViewModel item, CancellationToken cancelled)
    {
        var read = await previews.ReadAsync(item.Item, ImageWidth, TextLength);
        cancelled.ThrowIfCancellationRequested();
        if (read.Image is not null) picture.Content = new Image { Source = read.Image, Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly };
        else if (read.Text is not null) picture.Content = CreateText(read.Text);
    }

    // The icon of a file may arrive after the file was selected.
    private static Image CreateIcon(FileItemViewModel item)
    {
        var icon = new Image { MaxWidth = IconSize, MaxHeight = IconSize };
        icon.SetBinding(Image.SourceProperty, new Binding(nameof(FileItemViewModel.Icon)) { Source = item });
        return icon;
    }

    private static Border CreateText(string text)
    {
        var lines = new TextBlock { Text = text, FontFamily = new FontFamily("Cascadia Mono, Consolas"), FontSize = 12, Opacity = 0.9 };
        var page = new Border { Child = lines, MaxWidth = 640, Padding = new Thickness(18, 14, 18, 14), CornerRadius = new CornerRadius(10), ClipToBounds = true };
        page.SetResourceReference(Border.BackgroundProperty, "Fill");
        return page;
    }
}
