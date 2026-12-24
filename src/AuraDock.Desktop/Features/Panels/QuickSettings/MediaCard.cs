using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.UseCases.Media;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal sealed class MediaCard : Border
{
    private static readonly TimeSpan CommandDelay = TimeSpan.FromMilliseconds(350);

    private readonly IMediaControl media;
    private readonly TextBlock title = new() { FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock artist = new() { FontSize = 12, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock playGlyph = GlyphText.Create("\uE768", 16);

    public MediaCard(IMediaControl media, PopupBrushes brushes, double cornerRadius)
    {
        this.media = media;
        var controls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        controls.Children.Add(CreateButton(GlyphText.Create("\uE892", 13), T("Previous"), brushes, media.SkipPreviousAsync));
        controls.Children.Add(CreateButton(playGlyph, T("Play or pause"), brushes, media.TogglePlaybackAsync));
        controls.Children.Add(CreateButton(GlyphText.Create("\uE893", 13), T("Next"), brushes, media.SkipNextAsync));

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(title);
        texts.Children.Add(artist);
        var layout = new DockPanel { Margin = new Thickness(12, 9, 8, 9) };
        DockPanel.SetDock(controls, System.Windows.Controls.Dock.Right);
        layout.Children.Add(controls);
        layout.Children.Add(texts);
        Child = layout;
        Background = brushes.Fill;
        CornerRadius = new CornerRadius(cornerRadius);
        Margin = new Thickness(4);
        Visibility = Visibility.Collapsed;
    }

    public async Task RefreshAsync()
    {
        var track = await media.GetTrackAsync();
        Visibility = track is null ? Visibility.Collapsed : Visibility.Visible;
        if (track is null) return;
        title.Text = track.Title;
        artist.Text = track.Artist;
        artist.Visibility = track.Artist.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        playGlyph.Text = track.IsPlaying ? "\uE769" : "\uE768";
    }

    private HoverButton CreateButton(TextBlock glyph, string toolTip, PopupBrushes brushes, Func<Task> command)
    {
        var host = new Border { Width = 32, Height = 32, Child = glyph };
        return new HoverButton(host, Brushes.Transparent, brushes.FillHover, 16, async () =>
        {
            await command();
            await Task.Delay(CommandDelay);
            await RefreshAsync();
        }) { ToolTip = toolTip };
    }
}
