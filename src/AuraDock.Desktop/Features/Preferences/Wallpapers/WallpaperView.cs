using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.Preferences.Wallpapers;

internal sealed class WallpaperView : StackPanel
{
    private static readonly (string Text, WallpaperMode Mode)[] Modes =
        [(T("One picture"), WallpaperMode.Single), (T("Slideshow"), WallpaperMode.Slideshow), (T("Day and night"), WallpaperMode.DayAndNight)];
    private static readonly int[] Intervals = [5, 15, 30, 60, 180, 1440];
    private static readonly int[] DayHours = [5, 6, 7, 8];
    private static readonly int[] NightHours = [17, 18, 19, 20];

    private readonly WallpaperRotation rotation;
    private readonly Window owner;
    private readonly StackPanel options = new();
    private readonly StackPanel gallery = new();
    private bool isChoosingNight;

    public WallpaperView(WallpaperRotation rotation, Window owner)
    {
        this.rotation = rotation;
        this.owner = owner;
        Children.Add(options);
        Children.Add(gallery);
        Loaded += (_, _) => Render();
    }

    private WallpaperSettings Settings => rotation.Settings;

    private void Render()
    {
        options.Children.Clear();
        Add(new ChoiceRow(T("Mode"), () => Modes.Select(mode => CreateItem(mode.Text, Settings.Mode == mode.Mode, settings => settings with { Mode = mode.Mode })).ToList()));
        if (Settings.Mode == WallpaperMode.Slideshow) AddSlideshow();
        if (Settings.Mode == WallpaperMode.DayAndNight) AddDayAndNight();
        Add(new ActionRow(T("Your pictures"), T("Add…"), AddImagesAsync, T("A copy stays in the Aura Dock folder.")));
        RenderGallery();
    }

    private void AddSlideshow()
    {
        var collections = rotation.GetAll().Select(wallpaper => wallpaper.Collection).Distinct().Prepend("").ToList();
        Add(new ChoiceRow(T("Switch between"), () => collections.Select(name => CreateItem(name.Length == 0 ? T("All", "feminine") : Wallpaper.GetTitle(name), Settings.SlideshowCollection == name, settings => settings with { SlideshowCollection = name })).ToList()));
        Add(new ChoiceRow(T("Switch every"), () => Intervals.Select(minutes => CreateItem(FormatInterval(minutes), Settings.IntervalMinutes == minutes, settings => settings with { IntervalMinutes = minutes })).ToList()));
        Add(SwitchRow.Create(T("Random order"), () => Settings.IsShuffled, value => rotation.Edit(settings => settings with { IsShuffled = value })));
        Add(new ActionRow(T("Next picture"), T("Switch now"), () => RunAsync(rotation.ShowNext)));
    }

    private void AddDayAndNight()
    {
        Add(new ChoiceRow(T("Choosing the picture for"), () =>
        [
            new ChoiceItem(T("Day"), !isChoosingNight, () => ChooseTarget(false)),
            new ChoiceItem(T("Night"), isChoosingNight, () => ChooseTarget(true))
        ], T("Choose here and then click the picture below.")));
        Add(new ChoiceRow(T("The day starts at"), () => DayHours.Select(hour => CreateItem($"{hour} h", Settings.DayStartsAt == hour, settings => settings with { DayStartsAt = hour })).ToList()));
        Add(new ChoiceRow(T("The night starts at"), () => NightHours.Select(hour => CreateItem($"{hour} h", Settings.NightStartsAt == hour, settings => settings with { NightStartsAt = hour })).ToList()));
    }

    private void RenderGallery()
    {
        gallery.Children.Clear();
        var current = rotation.CurrentPath;
        foreach (var collection in rotation.GetAll().GroupBy(wallpaper => wallpaper.Collection))
        {
            gallery.Children.Add(new TextBlock { Text = Wallpaper.GetTitle(collection.Key), FontWeight = FontWeights.Bold, FontSize = 15, Margin = new Thickness(0, 22, 0, 10) });
            var cards = new WrapPanel();
            foreach (var wallpaper in collection)
            {
                cards.Children.Add(new WallpaperCard(wallpaper, GetBadge(wallpaper, current), async () => await ChooseAsync(wallpaper), wallpaper.IsOwn ? async () => await RemoveAsync(wallpaper) : null));
            }
            gallery.Children.Add(cards);
        }
        if (gallery.Children.Count == 0) gallery.Children.Add(new TextBlock { Text = T("No pictures in the gallery."), Opacity = 0.7, Margin = new Thickness(0, 20, 0, 0) });
    }

    private string GetBadge(Wallpaper wallpaper, string current)
    {
        if (Settings.Mode != WallpaperMode.DayAndNight) return WallpaperSchedule.IsSame(wallpaper.Path, current) ? T("In use") : "";
        var isDay = WallpaperSchedule.IsSame(wallpaper.Path, Settings.DayPath);
        var isNight = WallpaperSchedule.IsSame(wallpaper.Path, Settings.NightPath);
        return (isDay, isNight) switch
        {
            (true, true) => T("Day and night"),
            (true, _) => T("Day"),
            (_, true) => T("Night"),
            _ => ""
        };
    }

    private async Task ChooseAsync(Wallpaper wallpaper)
    {
        var isNight = isChoosingNight;
        await RunAsync(() =>
        {
            if (Settings.Mode == WallpaperMode.DayAndNight) rotation.Edit(settings => isNight ? settings with { NightPath = wallpaper.Path } : settings with { DayPath = wallpaper.Path });
            else rotation.Choose(wallpaper);
        });
    }

    private async Task AddImagesAsync()
    {
        var files = FilePicker.ChooseImages(owner, T("Add pictures"));
        if (files.Count == 0) return;
        await RunAsync(() =>
        {
            foreach (var file in files) rotation.Add(file);
        });
    }

    private async Task RemoveAsync(Wallpaper wallpaper)
    {
        var question = T($"Take \"{wallpaper.Name}\" out of the gallery?\n\nOnly the copy of Aura Dock is deleted. The original picture stays where it is.");
        if (!Confirmation.Ask(owner, question, T("Wallpaper"))) return;
        await RunAsync(() => rotation.Remove(wallpaper));
    }

    private ChoiceItem CreateItem(string text, bool isSelected, Func<WallpaperSettings, WallpaperSettings> change) => new(text, isSelected, () => RunAsync(() => rotation.Edit(change)));

    private Task ChooseTarget(bool isNight)
    {
        isChoosingNight = isNight;
        return Task.CompletedTask;
    }

    // The pills refresh themselves after this, so the page is rebuilt once they are done.
    private async Task RunAsync(Action action)
    {
        await PreferenceGuard.TryAsync(() => Task.Run(action), this);
        _ = Dispatcher.BeginInvoke(Render, System.Windows.Threading.DispatcherPriority.Background);
    }

    private void Add(PreferenceRow row) => options.Children.Add(PreferenceRowFactory.Create(row));

    private static string FormatInterval(int minutes) => minutes switch
    {
        < 60 => $"{minutes} min",
        1440 => T("1 day"),
        _ => $"{minutes / 60} h"
    };
}
