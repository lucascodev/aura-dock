using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.Terminal.Tabs;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Terminal.Options;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal;

internal sealed class TerminalWindow : Window
{
    private const double HeaderHeight = 44;
    private const double DarkLuminance = 128;

    private readonly TerminalServices services;
    private readonly TerminalActions actions;
    private readonly List<TerminalTab> tabs = [];
    private readonly StackPanel tools = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 6, 0, 0) };
    private readonly TabStrip strip;
    private readonly Grid content = new();
    private readonly DockPanel layout = new();
    private TerminalTab? selected;

    public TerminalWindow(TerminalServices services, TerminalActions actions, ShellTheme theme)
    {
        this.services = services;
        this.actions = actions;
        strip = new TabStrip(tools);
        Title = "Terminal";
        Width = 980;
        Height = 600;
        MinWidth = 420;
        MinHeight = 240;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.CanResize;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = Brushes.Transparent;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = 14;
        SetResourceReference(ForegroundProperty, "Ink");
        WindowPalette.Apply(Resources, theme);
        WindowChrome.SetWindowChrome(this, new WindowChrome { CaptionHeight = 0, ResizeBorderThickness = new Thickness(6), GlassFrameThickness = new Thickness(-1), CornerRadius = new CornerRadius(0), UseAeroCaptionButtons = false });

        layout.Children.Add(CreateHeader(theme));
        content.SetResourceReference(Panel.BackgroundProperty, "TerminalBack");
        layout.Children.Add(content);
        Content = layout;
        ApplyColors();
        SourceInitialized += (_, _) => WindowGlass.Apply(this, IsDark);
        Activated += (_, _) => FocusTerminal();
        StateChanged += (_, _) => layout.Margin = WindowState == WindowState.Maximized ? SystemParameters.WindowResizeBorderThickness : new Thickness(0);
        PreviewKeyDown += OnKeyDown;
        Closing += OnClosing;
        services.Preferences.Changed += OnSettingsChanged;
        Closed += (_, _) => services.Preferences.Changed -= OnSettingsChanged;
    }

    private TerminalScheme Scheme => TerminalScheme.Find(services.Preferences.Settings.Scheme);
    private bool IsDark => RgbColor.FromHex(Scheme.Background).Luminance < DarkLuminance;

    public void AddTab(TerminalProfile profile, string folder)
    {
        var pane = new TerminalPane(profile, folder, services, actions);
        TerminalTab? tab = null;
        tab = new TerminalTab(pane, () => Select(tab!), () => CloseTab(tab!, true));
        pane.Ended += () => CloseTab(tab, false);
        tabs.Add(tab);
        tab.Dragged += position => MoveTab(tab, strip.GetIndexAt(position));
        strip.Show(tabs);
        content.Children.Add(pane);
        Select(tab);
    }

    private Border CreateHeader(ShellTheme theme)
    {
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 14, 0) };
        buttons.Children.Add(CreateWindowButton("#FF5F57", "Fechar", Close));
        buttons.Children.Add(CreateWindowButton("#FEBC2E", "Minimizar", () => WindowState = WindowState.Minimized));
        buttons.Children.Add(CreateWindowButton("#28C840", "Ampliar ou restaurar", ToggleZoom));

        var add = CreateTool("\uE710", "Nova aba (Ctrl+Shift+T)", () => AddDefaultTab());
        var choose = CreateTool("\uE70D", "Escolher o shell", ShowProfiles);
        tools.Children.Add(add);
        tools.Children.Add(choose);

        var panel = new DockPanel();
        if (WindowControls.UseSymbols(buttons, theme)) strip.Margin = new Thickness(8, 0, 0, 0);
        panel.Children.Add(buttons);
        panel.Children.Add(strip);
        var header = new Border { Child = panel, Height = HeaderHeight, Padding = new Thickness(0, 0, 60, 0) };
        header.SetResourceReference(Border.BackgroundProperty, "TerminalBar");
        Panel.SetZIndex(header, 1);
        header.MouseLeftButtonDown += (_, arguments) =>
        {
            if (arguments.ClickCount == 2) ToggleZoom();
            else DragMove();
        };
        DockPanel.SetDock(header, System.Windows.Controls.Dock.Top);
        return header;
    }

    private void Select(TerminalTab tab)
    {
        selected = tab;
        // Hidden tabs keep their size, and their shells keep running.
        foreach (var other in tabs) other.Pane.Visibility = other == tab ? Visibility.Visible : Visibility.Hidden;
        UpdateTabs();
        FocusTerminal();
    }

    private void MoveTab(TerminalTab tab, int index)
    {
        if (tabs.IndexOf(tab) == index) return;
        tabs.Remove(tab);
        tabs.Insert(index, tab);
        strip.Show(tabs);
        UpdateTabs();
    }

    private void UpdateTabs()
    {
        for (var i = 0; i < tabs.Count; i++) tabs[i].SetState(tabs[i] == selected, tabs[i] != selected && (i + 1 == tabs.Count || tabs[i + 1] != selected));
    }

    private void CloseTab(TerminalTab tab, bool asksFirst)
    {
        var index = tabs.IndexOf(tab);
        if (index < 0 || (asksFirst && tab.Pane.IsBusy && !Confirm($"\"{tab.Pane.Title}\" ainda está em execução. Fechar mesmo assim?"))) return;
        tabs.RemoveAt(index);
        strip.Show(tabs);
        content.Children.Remove(tab.Pane);
        tab.Pane.Close();
        if (tabs.Count == 0) Close();
        else if (selected == tab) Select(tabs[Math.Min(index, tabs.Count - 1)]);
        else UpdateTabs();
    }

    private void AddDefaultTab()
    {
        var profile = TerminalProfiles.GetDefault(services);
        AddTab(profile, selected is { } current && !current.Pane.Profile.IsLinux && !profile.IsLinux ? current.Pane.Folder : TerminalProfiles.Home);
    }

    private void ShowProfiles()
    {
        var entries = TerminalProfiles.GetAll(services).Select(profile => new MenuEntry(profile.Name, () => AddTab(profile, TerminalProfiles.Home))).ToList();
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry("Plugins, aparência e shells…", actions.OpenSettings));
        var point = tools.PointToScreen(new Point(0, tools.ActualHeight));
        actions.ShowMenu(entries, PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice.Transform(point) ?? point);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        const ModifierKeys both = ModifierKeys.Control | ModifierKeys.Shift;
        switch (arguments.Key, Keyboard.Modifiers)
        {
            case (Key.T, both): AddDefaultTab(); break;
            case (Key.W, both) when selected is not null: CloseTab(selected, true); break;
            case (Key.Tab, ModifierKeys.Control): Move(1); break;
            case (Key.Tab, both): Move(-1); break;
            case (Key.OemComma, ModifierKeys.Control): actions.OpenSettings(); break;
            default: return;
        }
        arguments.Handled = true;
    }

    private void Move(int step)
    {
        if (selected is not null) Select(tabs[(tabs.IndexOf(selected) + step + tabs.Count) % tabs.Count]);
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs arguments)
    {
        var busy = tabs.Count(tab => tab.Pane.IsBusy);
        if (busy > 0 && !Confirm(busy == 1 ? "Há um comando em execução. Fechar mesmo assim?" : $"Há {busy} comandos em execução. Fechar mesmo assim?"))
        {
            arguments.Cancel = true;
            return;
        }
        foreach (var tab in tabs) tab.Pane.Close();
    }

    private bool Confirm(string question) => Confirmation.Ask(this, question, "Terminal", true);

    private void OnSettingsChanged() => Dispatcher.BeginInvoke(() =>
    {
        ApplyColors();
        WindowGlass.Apply(this, IsDark);
        foreach (var tab in tabs) tab.Pane.ApplySettings();
    });

    // The window follows the colors of the terminal, which may be light while the rest of the system is dark.
    private void ApplyColors()
    {
        var ink = Scheme.Foreground;
        Resources["Ink"] = ThemeColors.ToBrush(ink);
        Resources["SidebarFill"] = ThemeColors.ToBrush(ink, 0.05);
        Resources["Fill"] = ThemeColors.ToBrush(ink, 0.12);
        Resources["Divider"] = ThemeColors.ToBrush(ink, 0.12);
        Resources["Panel"] = ThemeColors.ToBrush(RgbColor.FromHex(Scheme.Background).MixWith(RgbColor.FromHex(ink), 0.08).ToHex());
        var opacity = services.Preferences.Settings.Opacity;
        var background = RgbColor.FromHex(Scheme.Background);
        Resources["TerminalBack"] = ThemeColors.ToBrush(Scheme.Background, opacity);
        Resources["TerminalBar"] = ThemeColors.ToBrush(background.MixWith(RgbColor.Black, IsDark ? 0.4 : 0.09).ToHex(), opacity);
    }

    private void FocusTerminal()
    {
        if (selected is { } tab) Dispatcher.BeginInvoke(() => tab.Pane.Focus());
    }

    private void ToggleZoom() => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private static Button CreateWindowButton(string color, string toolTip, Action execute)
    {
        var button = new Button { Style = (Style)Application.Current.FindResource("WindowButton"), Background = ThemeColors.ToBrush(color), ToolTip = toolTip, Focusable = false };
        button.Click += (_, _) => execute();
        return button;
    }

    private static Button CreateTool(string glyph, string toolTip, Action execute)
    {
        var button = new Button { Style = (Style)Application.Current.FindResource("ToolButton"), Content = glyph, ToolTip = toolTip, Focusable = false };
        button.Click += (_, _) => execute();
        return button;
    }
}
