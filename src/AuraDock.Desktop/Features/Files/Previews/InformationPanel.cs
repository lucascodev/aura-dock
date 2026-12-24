using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

// The details of what is selected, or of the folder when nothing is.
internal sealed class InformationPanel : ScrollViewer
{
    private const int ThumbnailWidth = 480;
    private const int MaximumTextLength = 1200;
    private const long MaximumPreviewBytes = 60 * 1024 * 1024;
    // Going through a list with the arrows does not read every file on the way.
    private static readonly TimeSpan ReadDelay = TimeSpan.FromMilliseconds(150);

    private readonly IFileTools tools;
    private readonly StackPanel body = new() { Margin = new Thickness(16, 18, 16, 18) };
    private readonly DispatcherTimer reading = new() { Interval = ReadDelay };
    private CancellationTokenSource cancellation = new();
    private IReadOnlyList<FileItem> shown = [];
    private string shownFolder = "";
    private string shownSummary = "";
    private Func<Task>? next;

    public InformationPanel(IFileTools tools)
    {
        this.tools = tools;
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        Focusable = false;
        Content = body;
        reading.Tick += OnReading;
    }

    public void Show(IReadOnlyList<FileItemViewModel> selection, FilesViewModel folder)
    {
        var items = selection.Select(item => item.Item).ToList();
        if (shown.SequenceEqual(items) && shownFolder == folder.CurrentPath && shownSummary == folder.Summary) return;
        Clear();
        shown = items;
        shownFolder = folder.CurrentPath;
        shownSummary = folder.Summary;
        switch (selection.Count)
        {
            case 0: ShowFolder(folder); break;
            case 1: ShowItem(selection[0]); break;
            default: ShowSeveral(items, folder.FolderIcon); break;
        }
    }

    // Nothing that is still being read will be shown.
    public void Clear()
    {
        reading.Stop();
        next = null;
        cancellation.Cancel();
        cancellation = new CancellationTokenSource();
        shown = [];
        shownFolder = "";
        body.Children.Clear();
        ScrollToTop();
    }

    private void ShowFolder(FilesViewModel folder)
    {
        AddHeading(CreateIcon(folder.FolderIcon), folder.Title);
        AddRow(T("Content"), folder.Summary);
        var path = folder.CurrentPath;
        if (LocationPath.AcceptsFiles(path)) ReadLater(() => ReadAsync(path, null, null, cancellation.Token));
    }

    private void ShowItem(FileItemViewModel item)
    {
        var icon = CreateIcon(item.Icon);
        // The icon of a file may arrive after the file was selected.
        if (item.Icon is null) icon.SetBinding(Image.SourceProperty, new System.Windows.Data.Binding(nameof(FileItemViewModel.Icon)) { Source = item });
        var preview = new ContentControl { Content = icon, Focusable = false };
        AddHeading(preview, item.Name);
        if (LocationPath.AcceptsFiles(item.Item.FullPath) && !item.Item.IsLocation) ReadLater(() => ReadAsync(item.Item.FullPath, item, preview, cancellation.Token));
    }

    private void ShowSeveral(IReadOnlyList<FileItem> items, ImageSource icon)
    {
        AddHeading(CreateIcon(icon), T($"{items.Count} items"));
        var files = items.Where(item => !item.IsFolder).ToList();
        var folders = items.Count - files.Count;
        if (files.Count > 0) AddRow(T("Files"), $"{files.Count} ({FileSizeFormatter.Format(files.Sum(file => file.Size))})");
        if (folders > 0) AddRow(T("Folders"), $"{folders}");
    }

    private void ReadLater(Func<Task> read)
    {
        next = read;
        reading.Start();
    }

    private async void OnReading(object? sender, EventArgs arguments)
    {
        reading.Stop();
        if (next is not { } read) return;
        next = null;
        try
        {
            await read();
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            // What the list already knew stays on the screen when the item cannot be read.
        }
    }

    private async Task ReadAsync(string path, FileItemViewModel? item, ContentControl? preview, CancellationToken cancelled)
    {
        // A folder of the network may take a while to answer.
        var details = await Task.Run(() => tools.GetDetails(path), cancelled);
        cancelled.ThrowIfCancellationRequested();
        AddRow(T("Type"), details.Kind);
        if (details.IsFolder) AddFolderSize(path);
        else if (item is not null) AddRow(T("Size"), item.Size);
        AddRow(T("Modified on"), RegionalDisplay.Current.FormatMoment(details.ModifiedAt));
        AddRow(T("Created on"), RegionalDisplay.Current.FormatMoment(details.CreatedAt));
        if (details.IsReadOnly) AddRow(T("Access"), T("Read only"));
        if (details.IsOnlineOnly) AddRow(T("Preview"), T("This file is only online. Open it to download."));
        else if (preview is not null && item is { Item: { IsFolder: false, Size: > 0 and <= MaximumPreviewBytes } }) await ShowPreviewAsync(path, preview, cancelled);
    }

    private async Task ShowPreviewAsync(string path, ContentControl preview, CancellationToken cancelled)
    {
        if (PreviewTypes.IsImage(path))
        {
            var image = await ThumbnailLoader.LoadAsync(path, ThumbnailWidth);
            cancelled.ThrowIfCancellationRequested();
            if (image is not null) preview.Content = new Image { Source = image, MaxHeight = 220, Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly };
            return;
        }
        var text = await tools.ReadTextAsync(path, MaximumTextLength);
        cancelled.ThrowIfCancellationRequested();
        if (!string.IsNullOrWhiteSpace(text)) preview.Content = CreateTextPreview(text);
    }

    // Measuring a large folder uses the disk a lot, so it waits until someone asks.
    private void AddFolderSize(string path)
    {
        var button = new Button { Style = (Style)FindResource("TextButton"), Content = T("Calculate"), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 };
        button.SetResourceReference(ForegroundProperty, "Accent");
        var value = new ContentControl { Content = button, Focusable = false };
        var cancelled = cancellation.Token;
        button.Click += async (_, _) => await MeasureAsync(path, value, cancelled);
        AddRow(T("Size"), value);
    }

    private async Task MeasureAsync(string path, ContentControl value, CancellationToken cancelled)
    {
        value.Content = CreateValue(T("Calculating…"));
        try
        {
            var measured = await tools.MeasureAsync(path, cancelled);
            value.Content = CreateValue(T($"{FileSizeFormatter.Format(measured.Bytes)} ({measured.Files:N0} files, {measured.Folders:N0} folders)"));
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            value.Content = CreateValue(T("Could not be calculated"));
        }
    }

    private void AddHeading(UIElement preview, string name)
    {
        body.Children.Add(preview);
        body.Children.Add(new TextBlock { Text = name, FontSize = 15, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 8) });
    }

    private void AddRow(string label, string value)
    {
        if (value.Length > 0) AddRow(label, CreateValue(value));
    }

    private void AddRow(string label, UIElement value)
    {
        body.Children.Add(new TextBlock { Text = label, FontSize = 12, Opacity = 0.6, Margin = new Thickness(0, 8, 0, 1) });
        body.Children.Add(value);
    }

    private static TextBlock CreateValue(string text) => new() { Text = text, FontSize = 13, TextWrapping = TextWrapping.Wrap };

    private static Image CreateIcon(ImageSource? icon) => new() { Source = icon, Width = 96, Height = 96 };

    private static Border CreateTextPreview(string text)
    {
        var content = new TextBlock { Text = text, FontFamily = new FontFamily("Cascadia Mono, Consolas"), FontSize = 10, Opacity = 0.85 };
        var preview = new Border { Child = content, Height = 160, Padding = new Thickness(10, 8, 10, 8), CornerRadius = new CornerRadius(8), ClipToBounds = true };
        preview.SetResourceReference(BackgroundProperty, "Fill");
        return preview;
    }
}
