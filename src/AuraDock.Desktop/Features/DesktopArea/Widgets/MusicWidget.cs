using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.UseCases.Media;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class MusicWidget : DockPanel, IDesktopWidget
{
    private const double CoverSize = 76;
    private const double CoverRadius = 10;
    private static readonly TimeSpan CommandDelay = TimeSpan.FromMilliseconds(350);

    private readonly IMediaControl media;
    private readonly PopupBrushes brushes;
    private readonly TextBlock title = new() { Text = T("Nothing playing"), FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock artist = new() { FontSize = 12, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock playGlyph = GlyphText.Create("\uE768", 15);
    private readonly TextBlock coverGlyph = GlyphText.Create("\uE8D6", 26);
    private readonly StackPanel controls = new() { Orientation = Orientation.Horizontal, Margin = new Thickness(-8, 4, 0, 0), IsEnabled = false, Opacity = 0.4 };
    private readonly Border cover;
    private (string Title, string Artist)? shown;

    public MusicWidget(IMediaControl media, PopupBrushes brushes)
    {
        this.media = media;
        this.brushes = brushes;
        cover = new Border { Width = CoverSize, Height = CoverSize, CornerRadius = new CornerRadius(CoverRadius), Background = brushes.Fill, Child = coverGlyph, Margin = new Thickness(0, 0, 14, 0) };
        controls.Children.Add(CreateButton(GlyphText.Create("\uE892", 13), T("Previous"), media.SkipPreviousAsync));
        controls.Children.Add(CreateButton(playGlyph, T("Play or pause"), media.TogglePlaybackAsync));
        controls.Children.Add(CreateButton(GlyphText.Create("\uE893", 13), T("Next"), media.SkipNextAsync));

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(title);
        texts.Children.Add(artist);
        texts.Children.Add(controls);
        SetDock(cover, System.Windows.Controls.Dock.Left);
        Children.Add(cover);
        Children.Add(texts);
    }

    public async Task UpdateAsync()
    {
        var track = await media.GetTrackAsync();
        controls.IsEnabled = track is not null;
        controls.Opacity = track is null ? 0.4 : 1;
        playGlyph.Text = track is { IsPlaying: true } ? "\uE769" : "\uE768";
        var current = track is null ? ((string, string)?)null : (track.Title, track.Artist);
        if (current == shown) return;
        shown = current;
        title.Text = track?.Title ?? T("Nothing playing");
        title.ToolTip = track?.Title;
        artist.Text = track?.Artist ?? "";
        ShowCover(track is null ? null : await LoadCoverAsync(track));
    }

    private void ShowCover(ImageSource? image)
    {
        cover.Background = image is null ? brushes.Fill : new ImageBrush(image) { Stretch = Stretch.UniformToFill };
        coverGlyph.Visibility = image is null ? Visibility.Visible : Visibility.Collapsed;
    }

    private async Task<ImageSource?> LoadCoverAsync(MediaTrack track)
    {
        var bytes = await media.GetCoverAsync();
        // The track can change while its cover is being read.
        if (bytes is null || shown != (track.Title, track.Artist)) return null;
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = (int)CoverSize * 2;
            image.StreamSource = new MemoryStream(bytes);
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception exception) when (exception is NotSupportedException or IOException or FormatException)
        {
            return null;
        }
    }

    private HoverButton CreateButton(TextBlock glyph, string toolTip, Func<Task> command)
    {
        var host = new Border { Width = 32, Height = 32, Child = glyph };
        return new HoverButton(host, Brushes.Transparent, brushes.FillHover, 16, async () =>
        {
            await command();
            await Task.Delay(CommandDelay);
            await UpdateAsync();
        }) { ToolTip = toolTip };
    }
}
