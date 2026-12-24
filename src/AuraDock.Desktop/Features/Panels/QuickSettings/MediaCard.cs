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
    private readonly bool isModule;
    private readonly TextBlock title = new() { FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock artist = new() { FontSize = 12, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock playGlyph = GlyphText.Create("\uE768", 16);

    public MediaCard(IMediaControl media, PopupBrushes brushes, double cornerRadius, bool isModule)
    {
        this.isModule = isModule;
        this.media = media;
        var controls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        controls.Children.Add(CreateButton(GlyphText.Create("\uE892", 13), T("Previous"), brushes, media.SkipPreviousAsync));
        controls.Children.Add(CreateButton(playGlyph, T("Play or pause"), brushes, media.TogglePlaybackAsync));
        controls.Children.Add(CreateButton(GlyphText.Create("\uE893", 13), T("Next"), brushes, media.SkipNextAsync));

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(title);
        texts.Children.Add(artist);
        var layout = new DockPanel { Margin = isModule ? new Thickness(14, 12, 14, 8) : new Thickness(12, 9, 8, 9) };
        if (isModule) controls.HorizontalAlignment = HorizontalAlignment.Center;
        DockPanel.SetDock(controls, isModule ? System.Windows.Controls.Dock.Bottom : System.Windows.Controls.Dock.Right);
        layout.Children.Add(controls);
        layout.Children.Add(texts);
        Child = layout;
        Background = isModule ? null : brushes.Fill;
        CornerRadius = new CornerRadius(cornerRadius);
        Margin = new Thickness(isModule ? 0 : 4);
        ShowNothing();
    }

    public async Task RefreshAsync()
    {
        var track = await media.GetTrackAsync();
        if (track is null)
        {
            ShowNothing();
            return;
        }
        Visibility = Visibility.Visible;
        title.Text = track.Title;
        artist.Text = track.Artist;
        artist.Visibility = track.Artist.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        playGlyph.Text = track.IsPlaying ? "\uE769" : "\uE768";
    }

    // A module keeps its place, because the others are arranged around it.
    private void ShowNothing()
    {
        Visibility = isModule ? Visibility.Visible : Visibility.Collapsed;
        title.Text = T("Nothing playing");
        artist.Visibility = Visibility.Collapsed;
        playGlyph.Text = "\uE768";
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
