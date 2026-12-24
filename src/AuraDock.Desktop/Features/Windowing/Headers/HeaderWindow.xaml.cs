using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.TopBar;
using AuraDock.Domain.Theming.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing.Headers;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Headers;

public partial class HeaderWindow : Window
{
    private const double CornerRadiusLength = 8;
    private const double InactiveTitleOpacity = 0.55;
    private const double SymbolCoverScale = 16.0 / 12;
    private const double BaseDpi = 96;
    private const double TitleRoom = 84;
    private const double SymbolTitleRoom = 112;
    private const double LargestSymbol = 22;
    private const double LightLuminance = 150;
    private static readonly TimeSpan BlendTime = TimeSpan.FromMilliseconds(160);
    private const int OffScreen = -32000;

    private WindowHeader? header;
    private string background = "";
    private string bottomLine = "";
    private bool showsTitle = true;
    private WindowButtonStyle buttonStyle = WindowButtonStyle.Colors;

    public HeaderWindow()
    {
        InitializeComponent();
        Left = OffScreen;
        Top = OffScreen;
        Handle = new WindowInteropHelper(this).EnsureHandle();
        WindowPlatform.Surfaces.DisableActivation(Handle);

        CloseButton.Click += (_, _) => CommandRequested?.Invoke(WindowCommand.Close);
        MinimizeButton.Click += (_, _) => CommandRequested?.Invoke(WindowCommand.Minimize);
        ZoomButton.Click += (_, _) => CommandRequested?.Invoke(WindowCommand.ToggleMaximize);
        Surface.MouseLeftButtonDown += OnSurfacePressed;
        Surface.MouseMove += (_, arguments) => Cursor = GetCursor(FindZone(arguments));
        Surface.MouseRightButtonUp += (_, arguments) => MenuRequested?.Invoke(ToScreen(arguments));
    }

    internal nint Handle { get; }

    internal event Action<HeaderZone>? Pressed;
    internal event Action<WindowCommand>? CommandRequested;
    internal event Action<Point>? MenuRequested;

    internal void Apply(ShellTheme theme, HeaderColors colors)
    {
        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = theme.Header.FontSize;
        Foreground = ThemeColors.ToBrush(colors.Text);
        if (header is null or { Coverage: HeaderCoverage.Full }) SetBackground(colors.Background);
        showsTitle = theme.Header.ShowTitle;
        UseButtons(theme.Header.Buttons);
        UpdateTitleVisibility();
    }

    private bool UsesSymbols => buttonStyle != WindowButtonStyle.Colors;

    private void UseButtons(WindowButtonStyle style)
    {
        var hasChanged = style != buttonStyle;
        buttonStyle = style;
        UpdateSymbolColors(background);
        if (header is null) Resources["SymbolSize"] = LargestSymbol;
        if (!hasChanged) return;
        foreach (var (button, name) in new[] { (CloseButton, "Close"), (MinimizeButton, "Minimize"), (ZoomButton, "Zoom") })
        {
            button.ClearValue(WidthProperty);
            button.Style = (Style)Resources[UsesSymbols ? "HeaderSymbol" : "HeaderButton"];
            button.Tag = Resources[name + style switch { WindowButtonStyle.Symbols => "Symbol", WindowButtonStyle.Arrows => "Arrow", _ => "Glyph" }];
        }
        TitleText.Margin = new Thickness(UsesSymbols ? SymbolTitleRoom : TitleRoom, 0, UsesSymbols ? SymbolTitleRoom : TitleRoom, 0);
        if (header is not null) Arrange(header);
    }

    // In some apps the overlay is only as tall as the original symbols, and a larger circle would be cut.
    private void FitSymbols(double pixels) =>
        Resources["SymbolSize"] = Math.Clamp(Math.Floor(pixels / VisualTreeHelper.GetDpi(this).DpiScaleY), 1, LargestSymbol);

    // Without a color of the app behind them, the circles must hide the original symbols by themselves.
    private void UpdateSymbolColors(string behind)
    {
        var ink = behind.Length > 0 && RgbColor.FromHex(behind).Luminance > LightLuminance ? "#1E1E22" : "#FFFFFF";
        Resources["SymbolInk"] = ThemeColors.ToBrush(ink);
        var fill = buttonStyle == WindowButtonStyle.Arrows ? 0 : 0.12;
        Resources["SymbolFill"] = behind.Length > 0 ? ThemeColors.ToBrush(ink, fill) : ThemeColors.ToBrush("#4A4A50");
        Resources["SymbolHover"] = behind.Length > 0 ? ThemeColors.ToBrush(ink, 0.24) : ThemeColors.ToBrush("#66666D");
    }

    internal PictureLayer? Draw()
    {
        if (header is null || header.Bounds.Width < 1 || header.Bounds.Height < 1 || Surface.ActualWidth <= 0) return null;
        var width = (int)header.Bounds.Width;
        var height = (int)header.Bounds.Height;
        var bitmap = new RenderTargetBitmap(width, height, BaseDpi * width / Surface.ActualWidth, BaseDpi * height / Surface.ActualHeight, PixelFormats.Pbgra32);
        bitmap.Render(Surface);
        var pixels = new uint[width * height];
        bitmap.CopyPixels(pixels, width * 4, 0);
        return new PictureLayer((int)header.Bounds.Left, (int)header.Bounds.Top, width, height, pixels);
    }

    // Without a background the original buttons would show through.
    internal bool HasBackground => background.Length > 0;

    // A small correction fades in, because a jump of color beside the header catches the eye.
    internal void Blend(HeaderColorSample sample, bool isGradual)
    {
        if (sample.BottomLine != bottomLine)
        {
            bottomLine = sample.BottomLine;
            Surface.BorderThickness = new Thickness(0, 0, 0, 1);
            Surface.BorderBrush = ThemeColors.ToBrush(bottomLine);
        }
        if (!isGradual || Surface.Background is not SolidColorBrush current)
        {
            SetBackground(sample.Background);
            return;
        }
        if (sample.Background == background) return;
        background = sample.Background;
        UpdateSymbolColors(background);
        var brush = new SolidColorBrush(current.Color);
        Surface.Background = brush;
        brush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(ThemeColors.ToBrush(background).Color, BlendTime));
    }

    internal void SetBackground(string color)
    {
        if (color == background) return;
        background = color;
        UpdateSymbolColors(color);
        Surface.Background = ThemeColors.ToBrush(color);
    }

    internal void Update(WindowHeader current)
    {
        // While an app is dragged only the bounds change, and those are applied by the caller.
        if (header is not null && header with { Bounds = current.Bounds } == current)
        {
            header = current;
            return;
        }
        if (header?.Coverage != current.Coverage) Arrange(current);
        header = current;
        FitSymbols(current.Bounds.Height);
        UpdateTitleVisibility();
        TitleText.Text = current.Title;
        TitleText.Opacity = current.IsActive ? 1 : InactiveTitleOpacity;
        Buttons.Tag = current.IsActive ? "Active" : current.Coverage == HeaderCoverage.Dots ? "InactiveOpaque" : "Inactive";
        CloseButton.IsEnabled = current.CanClose;
        MinimizeButton.IsEnabled = current.CanMinimize;
        ZoomButton.IsEnabled = current.CanMaximize;
        var radius = current.HasRoundedCorners ? CornerRadiusLength : 0;
        Surface.CornerRadius = new CornerRadius(current.Coverage == HeaderCoverage.Full ? radius : 0, Math.Max(0, current.Coverage == HeaderCoverage.Full ? radius : radius - 1), 0, 0);
    }

    // On the right side the buttons keep the order people expect from Windows, with close at the corner.
    private void Arrange(WindowHeader current)
    {
        var isFull = current.Coverage == HeaderCoverage.Full;
        Buttons.Children.Clear();
        var startsAtLeft = isFull && !UsesSymbols;
        foreach (var button in startsAtLeft ? [CloseButton, MinimizeButton, ZoomButton] : new[] { MinimizeButton, ZoomButton, CloseButton }) Buttons.Children.Add(button);
        bottomLine = "";
        Surface.BorderThickness = new Thickness(0);
        Buttons.LayoutTransform = Transform.Identity;
        Buttons.HorizontalAlignment = startsAtLeft ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        Buttons.Margin = startsAtLeft ? new Thickness(8, 0, 0, 0) : new Thickness(0, 0, UsesSymbols ? 6 : 10, 0);
        if (current.Coverage == HeaderCoverage.Dots) PlaceOverSymbols(current.ButtonSpacing);
    }

    // Each dot grows enough to hide the original symbol, and everything around it stays visible and clickable.
    private void PlaceOverSymbols(double spacing)
    {
        background = "";
        UpdateSymbolColors(background);
        Surface.Background = null;
        Buttons.Margin = new Thickness(0);
        // The gray circles are already large enough.
        var scale = UsesSymbols ? 1 : SymbolCoverScale;
        Buttons.LayoutTransform = new ScaleTransform(scale, scale);
        foreach (Button button in Buttons.Children) button.Width = spacing / scale;
    }

    private void UpdateTitleVisibility() =>
        TitleText.Visibility = showsTitle && header?.Coverage == HeaderCoverage.Full ? Visibility.Visible : Visibility.Collapsed;

    private void OnSurfacePressed(object sender, MouseButtonEventArgs arguments)
    {
        arguments.Handled = true;
        var zone = FindZone(arguments);
        if (arguments.ClickCount == 2 && zone == HeaderZone.Caption)
        {
            if (header is { CanMaximize: true }) CommandRequested?.Invoke(WindowCommand.ToggleMaximize);
            return;
        }
        Pressed?.Invoke(zone);
    }

    private HeaderZone FindZone(MouseEventArgs arguments)
    {
        var position = arguments.GetPosition(Surface);
        return HeaderZones.Find(position.X, position.Y, Surface.ActualWidth, header?.CanResize == true, header?.Coverage ?? HeaderCoverage.Full);
    }

    private Point ToScreen(MouseEventArgs arguments)
    {
        var point = PointToScreen(arguments.GetPosition(this));
        return PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice.Transform(point) ?? point;
    }

    private static Cursor GetCursor(HeaderZone zone) => zone switch
    {
        HeaderZone.Top => Cursors.SizeNS,
        HeaderZone.TopLeft => Cursors.SizeNWSE,
        HeaderZone.TopRight => Cursors.SizeNESW,
        _ => Cursors.Arrow
    };
}
