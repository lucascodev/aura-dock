using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Windowing.Previews;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Windowing.Overview;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Overview;

// The windows of one app beside its icon. Live copies need a window without per-pixel transparency, which the other panels have.
internal sealed class WindowPicker : Window
{
    private const double UsableShare = 0.9;
    private const double LightLuminance = 150;
    private static readonly ScreenRect UnknownShape = new(0, 0, 16, 10);

    private readonly ShellTheme theme;
    private readonly double scale;
    private readonly PopupBrushes brushes;
    private readonly IconLoader icons;
    private readonly IWindowThumbnails thumbnails;
    private readonly WindowPreviews previews;
    private readonly Canvas canvas = new();
    private readonly List<OverviewItem> items = [];
    private bool isClosing;

    public WindowPicker(ShellTheme theme, double scale, IconLoader icons, WindowPreviews previews, IWindowThumbnails thumbnails)
    {
        this.theme = theme;
        this.scale = scale;
        this.icons = icons;
        this.thumbnails = thumbnails;
        this.previews = previews;
        brushes = new PopupBrushes(theme);
        Title = T("Windows");
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = 13;
        Foreground = brushes.Text;
        Background = ThemeColors.ToBrush(theme.Menu.BackgroundColor);
        Content = canvas;
        SourceInitialized += (_, _) => WindowGlass.Apply(this, RgbColor.FromHex(theme.Menu.BackgroundColor).Luminance < LightLuminance);
        Deactivated += (_, _) => CloseOnce();
        Closing += (_, _) => isClosing = true;
        Closed += (_, _) => Clear();
        PreviewKeyDown += OnKeyDown;
    }

    public event Action<AppWindow>? WindowChosen;
    public event Action<AppWindow>? CloseRequested;

    public void Show(IReadOnlyList<AppWindow> windows, Func<Size, Point> place)
    {
        Clear();
        var isColumn = theme.Dock.Position != DockPosition.Bottom;
        var layout = PickerLayout.Create(windows.Select(GetShape).ToList(), SystemParameters.PrimaryScreenWidth * UsableShare, isColumn);
        Width = layout.Width;
        Height = layout.Height;
        // The placement counts with the room that the other panels leave for their shadow.
        var position = place(new Size(Width + (2 * PopupSurface.ShadowRoom), Height + (2 * PopupSurface.ShadowRoom)));
        Left = position.X + PopupSurface.ShadowRoom;
        Top = position.Y + PopupSurface.ShadowRoom;

        var host = new WindowInteropHelper(this).EnsureHandle();
        for (var i = 0; i < windows.Count; i++)
        {
            var window = windows[i];
            var bounds = layout.Places[i];
            var pixels = new ScreenRect(bounds.Left * scale, bounds.Top * scale, bounds.Width * scale, bounds.Height * scale);
            var item = new OverviewItem(host, window, pixels, pixels, theme, brushes, icons, thumbnails, () => Choose(window), () => CloseRequested?.Invoke(window), previews.Find(window.Handle));
            items.Add(item);
            foreach (var element in item.Elements) canvas.Children.Add(element);
            item.Place(1, scale, 1);
        }
        if (!IsVisible) Show();
        Activate();
    }

    public void CloseOnce()
    {
        if (isClosing) return;
        isClosing = true;
        Close();
    }

    // A minimized window is kept by Windows off the screen, with a size that says nothing.
    private ScreenRect GetShape(AppWindow window)
    {
        if (!window.IsMinimized) return window.Bounds;
        return previews.Find(window.Handle)?.Original is { } picture ? new ScreenRect(0, 0, picture.PixelWidth, picture.PixelHeight) : UnknownShape;
    }

    private void Choose(AppWindow window)
    {
        CloseOnce();
        WindowChosen?.Invoke(window);
    }

    private void OnKeyDown(object sender, KeyEventArgs arguments)
    {
        if (arguments.Key != Key.Escape) return;
        arguments.Handled = true;
        CloseOnce();
    }

    private void Clear()
    {
        foreach (var item in items) item.Dispose();
        items.Clear();
        canvas.Children.Clear();
    }
}
