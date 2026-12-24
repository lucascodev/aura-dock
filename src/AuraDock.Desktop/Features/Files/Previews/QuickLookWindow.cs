using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

internal sealed class QuickLookWindow : GlassWindow
{
    private const int MaximumTextLength = 200_000;
    private const int MaximumImageWidth = 1600;
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tif", ".tiff", ".ico", ".webp", ".heic" };

    private readonly ContentControl body = new() { Margin = new Thickness(18, 0, 18, 18), HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public QuickLookWindow(FileItemViewModel item, IFileTools tools, ShellTheme theme) : base(item.Name, theme, true)
    {
        Width = 820;
        Height = 620;
        MinWidth = 320;
        MinHeight = 240;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        body.Content = CreateSummary(item);
        SetBody(body);
        PreviewKeyDown += OnPreviewKeyDown;
        Loaded += async (_, _) => await LoadAsync(item, tools);
    }

    private async Task LoadAsync(FileItemViewModel item, IFileTools tools)
    {
        if (item.Item.IsFolder) return;
        var path = item.Item.FullPath;
        try
        {
            if (ImageExtensions.Contains(Path.GetExtension(path)))
            {
                body.Content = new Image { Source = await Task.Run(() => LoadImage(path)), Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly };
            }
            else if (await tools.ReadTextAsync(path, MaximumTextLength) is { Length: > 0 } text)
            {
                body.Content = CreateText(text);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException or FormatException or System.Runtime.InteropServices.ExternalException)
        {
            // The summary with icon, size and date stays on screen when the content cannot be shown.
        }
    }

    private static BitmapSource LoadImage(string path)
    {
        using var stream = File.OpenRead(path);
        var width = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None).PixelWidth;
        stream.Position = 0;
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        if (width > MaximumImageWidth) image.DecodePixelWidth = MaximumImageWidth;
        image.StreamSource = stream;
        image.EndInit();
        image.Freeze();
        return image;
    }

    private static StackPanel CreateSummary(FileItemViewModel item)
    {
        var summary = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        summary.Children.Add(new Image { Source = item.Icon, Width = 128, Height = 128 });
        summary.Children.Add(new TextBlock { Text = item.Name, FontSize = 18, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 14, 0, 4) });
        summary.Children.Add(new TextBlock { Text = $"{item.Size}  {item.Modified}".Trim(), Opacity = 0.7, TextAlignment = TextAlignment.Center });
        return summary;
    }

    private static TextBox CreateText(string text)
    {
        var view = new TextBox
        {
            Text = text,
            IsReadOnly = true,
            FontFamily = new FontFamily("Cascadia Mono, Consolas"),
            FontSize = 13,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden
        };
        view.SetResourceReference(ForegroundProperty, "Ink");
        return view;
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key is not (Key.Space or Key.Escape)) return;
        arguments.Handled = true;
        Close();
    }
}
