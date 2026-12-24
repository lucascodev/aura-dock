using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Tabs;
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
    private readonly StackPanel tools = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 6, 0, 0) };
    private readonly TabStrip strip;
    private readonly TabGroup<TerminalTab> tabs;
    private readonly Grid content = new();
    private readonly DockPanel layout = new();

    public TerminalWindow(TerminalServices services, TerminalActions actions, ShellTheme theme)
    {
        this.services = services;
        this.actions = actions;
        strip = new TabStrip(tools);
        tabs = new TabGroup<TerminalTab>(strip);
        tabs.Selected += ShowPane;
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
        var tab = new TerminalTab(pane);
        tab.CloseRequested += () => CloseTab(tab, true);
        pane.Ended += () => CloseTab(tab, false);
        content.Children.Add(pane);
        tabs.Add(tab);
        tabs.Select(tab);
    }

    private Border CreateHeader(ShellTheme theme)
    {
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 14, 0) };
        buttons.Children.Add(CreateWindowButton("#FF5F57", T("Close"), Close));
        buttons.Children.Add(CreateWindowButton("#FEBC2E", T("Minimize"), () => WindowState = WindowState.Minimized));
        buttons.Children.Add(CreateWindowButton("#28C840", T("Zoom or restore"), ToggleZoom));

        var add = CreateTool("\uE710", T("New tab (Ctrl+Shift+T)"), () => AddDefaultTab());
        var choose = CreateTool("\uE70D", T("Choose the shell"), ShowProfiles);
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

    private void ShowPane(TerminalTab tab)
    {
        // Hidden tabs keep their size, and their shells keep running.
        foreach (var other in tabs.Tabs) other.Pane.Visibility = other == tab ? Visibility.Visible : Visibility.Hidden;
        FocusTerminal();
    }

    private void CloseTab(TerminalTab tab, bool asksFirst)
    {
        if (!tabs.Tabs.Contains(tab) || (asksFirst && tab.Pane.IsBusy && !Confirm(T($"\"{tab.Pane.Title}\" is still running. Close it anyway?")))) return;
        content.Children.Remove(tab.Pane);
        tabs.Remove(tab);
        tab.Pane.Close();
        if (tabs.Tabs.Count == 0) Close();
    }

    private void AddDefaultTab()
    {
        var profile = TerminalProfiles.GetDefault(services);
        AddTab(profile, tabs.Current is { } current && !current.Pane.Profile.IsLinux && !profile.IsLinux ? current.Pane.Folder : TerminalProfiles.Home);
    }

    private void ShowProfiles()
    {
        var entries = TerminalProfiles.GetAll(services).Select(profile => new MenuEntry(profile.Name, () => AddTab(profile, TerminalProfiles.Home))).ToList();
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Plugins, appearance and shells…"), actions.OpenSettings));
        var point = tools.PointToScreen(new Point(0, tools.ActualHeight));
        actions.ShowMenu(entries, PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice.Transform(point) ?? point);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        const ModifierKeys both = ModifierKeys.Control | ModifierKeys.Shift;
        switch (arguments.Key, Keyboard.Modifiers)
        {
            case (Key.T, both): AddDefaultTab(); break;
            case (Key.W, both) when tabs.Current is { } tab: CloseTab(tab, true); break;
            case (Key.Tab, ModifierKeys.Control): tabs.SelectNext(1); break;
            case (Key.Tab, both): tabs.SelectNext(-1); break;
            case (Key.OemComma, ModifierKeys.Control): actions.OpenSettings(); break;
            default: return;
        }
        arguments.Handled = true;
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs arguments)
    {
        var busy = tabs.Tabs.Count(tab => tab.Pane.IsBusy);
        if (busy > 0 && !Confirm(busy == 1 ? T("A command is running. Close anyway?") : T($"{busy} commands are running. Close anyway?")))
        {
            arguments.Cancel = true;
            return;
        }
        foreach (var tab in tabs.Tabs) tab.Pane.Close();
    }

    private bool Confirm(string question) => Confirmation.Ask(this, question, "Terminal", true);

    private void OnSettingsChanged() => Dispatcher.BeginInvoke(() =>
    {
        ApplyColors();
        WindowGlass.Apply(this, IsDark);
        foreach (var tab in tabs.Tabs) tab.Pane.ApplySettings();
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
        if (tabs.Current is { } tab) Dispatcher.BeginInvoke(() => tab.Pane.Focus());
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
