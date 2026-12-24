using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Launcher;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Overview;

internal sealed class OverviewWindow : Window
{
    private const double AnimationMs = 240;
    private const double SearchRoom = 92;
    private const double SideRoom = 48;
    private const double Gap = 40;
    private const double LabelRoom = 44;
    private const double TintOpacity = 0.55;

    private readonly ShellTheme theme;
    private readonly PopupBrushes brushes;
    private readonly IconLoader icons;
    private readonly IWindowThumbnails thumbnails;
    private readonly SearchBox search;
    private readonly LauncherView results;
    private readonly Canvas canvas = new();
    private readonly TextBlock message = new() { Text = "Nenhuma janela aberta", FontSize = 18, Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Visibility = Visibility.Collapsed };
    private readonly List<OverviewItem> items = [];
    private readonly double scale;
    private double progress;
    private double from;
    private double to = 1;
    private TimeSpan? startedAt;
    private Action? arrived;
    private bool isAnimating;
    private bool isClosing;

    public OverviewWindow(ShellTheme theme, double scale, GlassRenderer glass, IconLoader icons, IWindowThumbnails thumbnails, Func<SearchBox, LauncherView> createResults)
    {
        this.theme = theme;
        this.scale = scale;
        this.icons = icons;
        this.thumbnails = thumbnails;
        brushes = new PopupBrushes(theme);
        search = new SearchBox(brushes, "Digite para buscar") { Margin = new Thickness(0, 24, 0, 0), VerticalAlignment = VerticalAlignment.Top };
        results = createResults(search);

        Title = "Atividades";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        Left = 0;
        Top = theme.TopBar.Height;
        Width = SystemParameters.PrimaryScreenWidth;
        Height = SystemParameters.PrimaryScreenHeight - theme.TopBar.Height;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = 14;
        Foreground = Brushes.White;
        Background = Brushes.Black;
        Resources["Ink"] = brushes.Text;
        Resources["Fill"] = brushes.Fill;
        Resources["Divider"] = brushes.Divider;
        Resources["Accent"] = brushes.Accent;
        Content = CreateContent(glass);

        search.QueryChanged += OnQueryChanged;
        PreviewKeyDown += OnKeyDown;
        Loaded += (_, _) => search.FocusInput();
        Deactivated += (_, _) => CloseOnce();
        Closing += (_, _) => isClosing = true;
        Closed += (_, _) => Clear();
    }

    public event Action<AppWindow>? WindowChosen;
    public event Action<AppWindow>? CloseRequested;

    public void Show(IReadOnlyList<AppWindow> windows, bool isAnimated)
    {
        Clear();
        var host = new WindowInteropHelper(this).EnsureHandle();
        var origin = Top * scale;
        var ends = OverviewLayout.Arrange(windows.Select(window => window.Bounds).ToList(), GetArea(), Gap * scale, LabelRoom * scale);
        // Windows draws the copies in the order they are created, so the one in front comes last.
        for (var i = windows.Count - 1; i >= 0; i--)
        {
            var window = windows[i];
            items.Add(new OverviewItem(host, window, window.Bounds with { Top = window.Bounds.Top - origin }, ends[i], theme, brushes, icons, thumbnails, () => Choose(window), () => CloseRequested?.Invoke(window)));
        }
        foreach (var element in items.SelectMany(item => item.Elements)) canvas.Children.Add(element);
        message.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        Place(isAnimated ? 0 : 1);
        if (!IsVisible) Show();
        Activate();
        if (isAnimated) Animate(1, null);
    }

    public void CloseOnce()
    {
        if (isClosing) return;
        isClosing = true;
        Close();
    }

    // Everything flies back to its place, and what was chosen is already in front when the overview leaves.
    public void Leave(Action? finish = null)
    {
        if (isClosing || arrived is not null) return;
        Animate(0, () =>
        {
            finish?.Invoke();
            CloseOnce();
        });
    }

    private Grid CreateContent(GlassRenderer glass)
    {
        var bottomRoom = theme.Dock.Position == DockPosition.Bottom ? theme.Dock.Thickness + 40 : 40;
        results.Margin = new Thickness(0, SearchRoom, 0, bottomRoom);
        results.Width = Math.Min(Width * 0.86, LauncherSurface.GetGridWidth(theme.Launcher));
        results.HorizontalAlignment = HorizontalAlignment.Center;
        results.Visibility = Visibility.Collapsed;

        var root = new Grid { Background = glass.CreateBrush(new Rect(0, Top, Width, Height), theme.Launcher.Blur) ?? Brushes.Black };
        var tint = new Border { Background = ThemeColors.ToBrush("#1A1A1D", TintOpacity) };
        tint.MouseLeftButtonUp += (_, _) => Leave();
        root.Children.Add(tint);
        root.Children.Add(message);
        root.Children.Add(canvas);
        root.Children.Add(results);
        root.Children.Add(search);
        return root;
    }

    private ScreenRect GetArea()
    {
        var dock = theme.Dock;
        var dockRoom = dock.Thickness + dock.EdgeDistance + 24;
        var left = SideRoom + (dock.Position == DockPosition.Left ? dockRoom : 0);
        var right = SideRoom + (dock.Position == DockPosition.Right ? dockRoom : 0);
        var bottom = dock.Position == DockPosition.Bottom ? dockRoom : 24;
        return new ScreenRect(left * scale, SearchRoom * scale, (Width - left - right) * scale, (Height - SearchRoom - bottom) * scale);
    }

    private void Choose(AppWindow window) => Leave(() => WindowChosen?.Invoke(window));

    private void OnQueryChanged(string query)
    {
        var isSearching = query.Trim().Length > 0;
        results.Visibility = isSearching ? Visibility.Visible : Visibility.Collapsed;
        canvas.Visibility = isSearching ? Visibility.Collapsed : Visibility.Visible;
        message.Opacity = isSearching ? 0 : 0.7;
        Place(progress);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key == Key.Escape)
        {
            arguments.Handled = true;
            Leave();
        }
        else if (results.Visibility == Visibility.Visible)
        {
            results.HandleKey(arguments);
        }
    }

    private void Animate(double target, Action? finish)
    {
        from = progress;
        to = target;
        arrived = finish;
        startedAt = null;
        if (isAnimating) return;
        isAnimating = true;
        CompositionTarget.Rendering += OnFrame;
    }

    private void OnFrame(object? sender, EventArgs arguments)
    {
        var now = ((RenderingEventArgs)arguments).RenderingTime;
        startedAt ??= now;
        var elapsed = Math.Min(1, (now - startedAt.Value).TotalMilliseconds / AnimationMs);
        Place(from + ((to - from) * (1 - Math.Pow(1 - elapsed, 3))));
        if (elapsed < 1) return;
        StopFrames();
        var finish = arrived;
        finish?.Invoke();
        arrived = null;
    }

    private void Place(double value)
    {
        progress = value;
        // The copies are not part of the canvas, so they are hidden on their own during a search.
        var opacity = canvas.Visibility == Visibility.Visible ? 1 : 0;
        foreach (var item in items) item.Place(value, scale, opacity);
        search.Opacity = value;
    }

    private void StopFrames()
    {
        if (!isAnimating) return;
        isAnimating = false;
        CompositionTarget.Rendering -= OnFrame;
    }

    private void Clear()
    {
        StopFrames();
        foreach (var item in items) item.Dispose();
        items.Clear();
        canvas.Children.Clear();
    }
}
