using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Preferences;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using AuraDock.UseCases.Computer.Connectivity.Radios;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Desktop.Features.Panels.QuickSettings;

internal sealed class QuickSettingsView : StackPanel
{
    private const double PillRadius = 30;
    private static readonly TimeSpan RadioDelay = TimeSpan.FromMilliseconds(600);

    private readonly QuickSettingsServices services;
    private readonly PopupBrushes brushes;
    private readonly Action close;
    private readonly double radius;
    private readonly TileStyle style;
    private readonly ShellTheme theme;
    private readonly ToggleTile network;
    private readonly ToggleTile wireless;
    private readonly ToggleTile bluetooth;
    private readonly ToggleTile darkMode;
    private readonly ToggleTile quiet;
    private readonly ToggleTile night;
    private readonly StackPanel levels = new();
    private readonly MediaCard media;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(3) };
    private IReadOnlyList<RadioSwitch> radios = [];

    public QuickSettingsView(ShellTheme theme, QuickSettingsServices services, IReadOnlyList<(string Text, Action Execute)> powerActions, Action close)
    {
        this.theme = theme;
        this.services = services;
        this.close = close;
        brushes = new PopupBrushes(theme);
        style = theme.Panels.Tiles;
        radius = style switch
        {
            TileStyle.Pills => PillRadius,
            TileStyle.Modules => ModuleGrid.Radius,
            _ => Math.Max(4, theme.Menu.CornerRadius - 1)
        };

        network = CreateTile(T("Network"), "\uE839", () => OpenSettings("network"), "network", TileShape.Capsule);
        wireless = CreateTile("Wi-Fi", "\uE701", () => ToggleRadio(RadioType.Wireless), "network-wifi");
        bluetooth = CreateTile("Bluetooth", "\uE702", () => ToggleRadio(RadioType.Bluetooth), "bluetooth");
        darkMode = CreateTile(T("Dark mode"), "\uE793", ToggleDarkMode, "colors");
        quiet = CreateTile(T("Do Not Disturb"), "\uE708", ToggleQuiet, "quiethours", TileShape.Capsule);
        night = CreateTile(T("Night light"), "\uE706", ToggleNight, "display");
        media = new MediaCard(services.Media, brushes, IsPill ? 14 : radius, IsModular);

        if (IsModular) AddModules();
        else AddTiles(powerActions);

        AddVolume();
        ShowNetwork();
        ShowDarkMode();
        ShowQuiet();
        ShowNight();
        timer.Tick += async (_, _) => await RefreshAsync();
        Loaded += OnLoaded;
        Unloaded += (_, _) => timer.Stop();
    }

    private bool IsModular => style == TileStyle.Modules;

    private bool IsPill => style == TileStyle.Pills;

    private void AddTiles(IReadOnlyList<(string Text, Action Execute)> powerActions)
    {
        var tiles = new UniformGrid { Columns = theme.Panels.QuickSettingsColumns };
        foreach (var tile in new[] { network, wireless, bluetooth, darkMode, quiet, night }) tiles.Children.Add(tile);
        if (IsPill) Children.Add(new SystemRow(services.System, brushes, powerActions, close));
        foreach (var part in IsPill ? new UIElement[] { levels, tiles } : [tiles, levels]) Children.Add(part);
        if (theme.Panels.ShowMedia) Children.Add(media);
        if (!IsPill) Children.Add(CreateShortcuts());
    }

    private void AddModules()
    {
        var top = new ModuleGrid(theme);
        top.Add(network, 0, 0, 2);
        top.Add(wireless, 1, 0);
        top.Add(bluetooth, 1, 1);
        if (theme.Panels.ShowMedia) top.Add(media, 0, 2, 2, 2);
        top.Add(quiet, 2, 0, 2);
        top.Add(darkMode, 2, 2);
        top.Add(night, 2, 3);

        var bottom = new ModuleGrid(theme);
        var column = 0;
        foreach (var (icon, toolTip, execute) in GetShortcuts().Take(ModuleGrid.Columns))
        {
            bottom.Add(CreateShortcut(icon, toolTip, execute), 0, column++);
        }
        foreach (var part in new UIElement[] { top, levels, bottom }) Children.Add(part);
    }

    private async void OnLoaded(object sender, RoutedEventArgs arguments)
    {
        timer.Start();
        await RefreshAsync();
        await AddBrightnessAsync();
    }

    private async Task RefreshAsync()
    {
        ShowNetwork();
        ShowQuiet();
        await media.RefreshAsync();
        radios = await services.Radios.GetAsync();
        ShowRadio(wireless, RadioType.Wireless, T("No adapter"));
        ShowRadio(bluetooth, RadioType.Bluetooth, T("No adapter"));
    }

    private void ShowNetwork()
    {
        var status = services.Network.GetStatus();
        var isWired = status.Kind == NetworkKind.Ethernet;
        var name = status.Name.Length > 0 ? status.Name : T("Connected", "feminine");
        network.Show(status.Kind != NetworkKind.None, status.Kind switch
        {
            NetworkKind.Ethernet => $"Ethernet, {name}",
            NetworkKind.Wireless => name,
            _ => T("Disconnected")
        }, isWired ? "\uE839" : status.Kind == NetworkKind.Wireless ? "\uE701" : "\uF384");
    }

    private void ShowRadio(ToggleTile tile, RadioType type, string missing)
    {
        var radio = radios.FirstOrDefault(candidate => candidate.Type == type);
        tile.Show(radio?.IsOn ?? false, radio is null ? missing : radio.IsOn ? T("On") : T("Off"));
    }

    private async void ToggleRadio(RadioType type)
    {
        var radio = radios.FirstOrDefault(candidate => candidate.Type == type);
        if (radio is null)
        {
            OpenSettings(type == RadioType.Wireless ? "network-wifi" : "bluetooth");
            return;
        }
        await services.Radios.SetAsync(type, !radio.IsOn);
        await Task.Delay(RadioDelay);
        await RefreshAsync();
    }

    private void ToggleDarkMode()
    {
        services.ColorMode.SetDark(!services.ColorMode.IsDark);
        ShowDarkMode();
    }

    private void ShowDarkMode() => darkMode.Show(services.ColorMode.IsDark, services.ColorMode.IsDark ? T("On") : T("Off"));

    private async void ToggleQuiet()
    {
        if (!services.Quiet.IsAvailable)
        {
            OpenSettings("quiethours");
            return;
        }
        await Task.Run(services.Quiet.IsOn ? services.Quiet.TurnOff : () => services.Quiet.TurnOn());
        ShowQuiet();
    }

    private void ShowQuiet()
    {
        var end = services.Quiet.Settings.Until;
        quiet.Show(services.Quiet.IsOn, !services.Quiet.IsOn ? T("Off") : end is null ? T("On") : T($"Until {RegionalDisplay.Current.FormatTime(end.Value)}"));
    }

    // Turning it off here also leaves the schedule, which can be chosen again in the settings.
    private async void ToggleNight()
    {
        var mode = services.Colors.IsNight ? NightMode.Off : NightMode.On;
        await PreferenceGuard.TryAsync(() => Task.Run(() => services.Colors.Edit(settings => settings with { Night = mode })), this);
        ShowNight();
    }

    private void ShowNight() => night.Show(services.Colors.IsNight, services.Colors.Settings.Night switch
    {
        NightMode.On => T("On", "feminine"),
        NightMode.Off => T("Off", "feminine"),
        _ => T($"From {services.Colors.Settings.StartHour}:00 to {services.Colors.Settings.EndHour}:00")
    });

    private void AddVolume()
    {
        if (services.Volume.GetLevel() is not { } level) return;
        LevelSlider? slider = null;
        slider = new LevelSlider(T("Sound"), GetVolumeIcon(), level, brushes, radius, style, services.Volume.SetLevel, () =>
        {
            services.Volume.SetMuted(!services.Volume.IsMuted());
            slider!.ShowIcon(GetVolumeIcon());
        });
        levels.Children.Add(Frame(slider));
    }

    private UIElement Frame(LevelSlider slider) => IsModular ? ModuleGrid.CreateModule(slider, theme) : slider;

    private string GetVolumeIcon() => services.Volume.IsMuted() ? "\uE74F" : "\uE767";

    private async Task AddBrightnessAsync()
    {
        if (levels.Children.Count > 1) return;
        var level = await Task.Run(services.Brightness.GetLevel);
        if (level is null) return;
        levels.Children.Insert(0, Frame(new LevelSlider(T("Monitor brightness"), "\uE706", level.Value, brushes, radius, style, value => Task.Run(() => services.Brightness.SetLevel(value)))));
    }

    private UniformGrid CreateShortcuts()
    {
        var shortcuts = new UniformGrid { Rows = 1 };
        foreach (var (icon, toolTip, execute) in GetShortcuts()) shortcuts.Children.Add(CreateShortcut(icon, toolTip, execute));
        return shortcuts;
    }

    private IEnumerable<(string Icon, string ToolTip, Action Execute)> GetShortcuts() =>
    [
        ("\uE722", T("Take a screenshot"), () => services.System.OpenScreenCapture()),
        ("\uE7F4", T("Display"), () => services.System.OpenSettings("display")),
        ("\uE72E", T("Lock"), services.System.Lock),
        ("\uE713", T("Settings"), () => services.System.OpenSettings()),
        ("\uE945", T("Power"), () => services.System.OpenSettings("powersleep"))
    ];

    private HoverButton CreateShortcut(string icon, string toolTip, Action execute)
    {
        var host = new Border { Height = IsModular ? ModuleGrid.Unit : 38, Child = GlyphText.Create(icon, 16) };
        return new HoverButton(host, IsModular ? Brushes.Transparent : brushes.Fill, brushes.FillHover, radius, () =>
        {
            close();
            execute();
        }) { Margin = new Thickness(IsModular ? 0 : 4), ToolTip = toolTip };
    }

    private ToggleTile CreateTile(string title, string icon, Action toggle, string page, TileShape moduleShape = TileShape.Circle) =>
        new(title, icon, brushes, radius, IsModular ? moduleShape : IsPill ? TileShape.Pill : TileShape.Card, toggle, () => OpenSettings(page));

    private void OpenSettings(string page)
    {
        close();
        services.System.OpenSettings(page);
    }
}
