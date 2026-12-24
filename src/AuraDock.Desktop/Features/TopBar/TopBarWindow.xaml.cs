using System.Windows;
using System.Windows.Media;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Features.Tray;
using AuraDock.Domain.Theming.TopBar;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.TopBar;

public partial class TopBarWindow : Window
{
    private const string QuietSymbol = "\u263E  ";
    private const double PillGap = 3;
    private const double ItemRadius = 5;
    private const double CornerSize = 2;
    private const double GlassTintOpacity = 0.16;
    private const double HitTestOpacity = 0.004;

    private ShellTheme theme = new();
    private bool isInCorner;
    private bool isQuiet;
    private AppWindow? activeWindow;

    public TopBarWindow()
    {
        InitializeComponent();
        Tray = new TrayStrip((Style)Resources["BarItem"]);
        TrayHost.Content = Tray;
        StartButton.MouseLeftButtonUp += (_, _) => SystemMenuRequested?.Invoke(StartButton);
        AppButton.MouseLeftButtonUp += (_, _) => WindowMenuRequested?.Invoke(AppButton);
        CloseWindowButton.Click += (_, _) => RequestCommand(WindowCommand.Close);
        MinimizeWindowButton.Click += (_, _) => RequestCommand(WindowCommand.Minimize);
        ZoomWindowButton.Click += (_, _) => RequestCommand(WindowCommand.ToggleMaximize);
        ActivitiesButton.MouseLeftButtonUp += (_, _) => ActivitiesRequested?.Invoke();
        MouseMove += (_, arguments) => CheckHotCorner(arguments.GetPosition(this));
        MouseLeave += (_, _) => isInCorner = false;
        SearchButton.MouseLeftButtonUp += (_, _) => SearchRequested?.Invoke();
        NetworkButton.MouseLeftButtonUp += (_, _) => QuickSettingsRequested?.Invoke(NetworkButton);
        QuickSettingsButton.MouseLeftButtonUp += (_, _) => QuickSettingsRequested?.Invoke(QuickSettingsButton);
        ClockButton.MouseLeftButtonUp += (_, _) => CalendarRequested?.Invoke(ClockButton);
        CenterClockButton.MouseLeftButtonUp += (_, _) => CalendarRequested?.Invoke(CenterClockButton);
    }

    internal TrayStrip Tray { get; }

    internal FrameworkElement ClockAnchor => CenterClockButton.IsVisible ? CenterClockButton : ClockButton;

    // The panel also opens from the keyboard, when its button may be hidden.
    internal FrameworkElement QuickSettingsAnchor =>
        QuickSettingsButton.IsVisible ? QuickSettingsButton : NetworkButton.IsVisible ? NetworkButton : ClockAnchor;

    public event Action<FrameworkElement>? SystemMenuRequested;
    public event Action<FrameworkElement>? WindowMenuRequested;
    public event Action<FrameworkElement>? QuickSettingsRequested;
    public event Action<FrameworkElement>? CalendarRequested;
    public event Action? SearchRequested;
    public event Action? ActivitiesRequested;
    internal event Action<AppWindow, WindowCommand>? WindowCommandRequested;

    internal void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        var bar = theme.TopBar;
        var isCentered = bar.Clock == ClockPlacement.Center;

        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = bar.FontSize;
        WindowButtons.Visibility = ToVisibility(bar.ShowWindowButtons);
        AppButton.Visibility = ToVisibility(bar.ShowActiveApp);
        StartButton.Visibility = ToVisibility(!HasActivities);
        ActivitiesButton.Visibility = ToVisibility(HasActivities);
        ShapeItems();
        NetworkButton.Visibility = ToVisibility(bar.ShowNetworkAndSound);
        SearchButton.Visibility = ToVisibility(bar.ShowSearch);
        QuickSettingsButton.Visibility = ToVisibility(bar.ShowQuickSettings);
        ClockButton.Visibility = ToVisibility(!isCentered);
        CenterClockButton.Visibility = ToVisibility(isCentered);
        RestorePosition();
        UpdateClock();
    }

    internal void ApplyBackground(GlassRenderer glass)
    {
        var bar = theme.TopBar;
        var region = new Rect(0, 0, SystemParameters.PrimaryScreenWidth, bar.Height);

        Backdrop.Background = bar.Background == BarBackground.Glass ? glass.CreateBrush(region, theme.Dock.Blur) : null;
        Tint.Background = bar.Background switch
        {
            BarBackground.Solid => ThemeColors.ToBrush(bar.BackgroundColor),
            BarBackground.Glass => ThemeColors.ToBrush("#FFFFFF", GlassTintOpacity),
            // Fully transparent pixels would let clicks fall through the bar.
            _ => ThemeColors.ToBrush("#000000", HitTestOpacity)
        };
        Foreground = GetTextBrush(bar, glass, region);
    }

    internal void Update(ShellSnapshot snapshot)
    {
        ActiveApp.Text = snapshot.ActiveAppTitle;
        activeWindow = snapshot.ActiveWindow is { IsMinimized: false } window ? window : null;
        WindowButtons.IsEnabled = activeWindow is not null;
    }

    internal void SetNetwork(NetworkKind kind)
    {
        const string sound = "\uE767";
        var glyph = kind switch
        {
            NetworkKind.Ethernet => "\uE839",
            NetworkKind.Wireless => "\uE701",
            _ => "\uF384"
        };
        // The bar with activities has a single button for everything about the computer.
        NetworkGlyph.Text = HasActivities ? $"{glyph}   {sound}   \uE7E8" : $"{sound}   {glyph}";
    }

    internal void SetNotificationCount(int count)
    {
        NotificationDot.Fill = ThemeColors.ToBrush(theme.Appearance.AccentColor);
        CenterNotificationDot.Fill = NotificationDot.Fill;
        CenterNotificationDot.Visibility = NotificationDot.Visibility = ToVisibility(count > 0);
        CenterClockButton.ToolTip = ClockButton.ToolTip = count == 0 ? T("Calendar and notifications") : count == 1 ? T("1 notification") : T($"{count} notifications");
    }

    internal void SetQuiet(bool isQuiet)
    {
        this.isQuiet = isQuiet;
        UpdateClock();
    }

    internal void UpdateClock() => ClockText.Text = CenterClockText.Text = $"{(isQuiet ? QuietSymbol : "")}{ClockFormatter.Format(DateTime.Now, theme.TopBar)}";

    internal void RestorePosition()
    {
        if (Width != SystemParameters.PrimaryScreenWidth) Width = SystemParameters.PrimaryScreenWidth;
        if (Height != theme.TopBar.Height) Height = theme.TopBar.Height;
        if (Left != 0) Left = 0;
        if (Top != 0) Top = 0;
    }

    private bool HasActivities => theme.TopBar.Menu == BarMenu.Activities;

    private void ShapeItems()
    {
        var height = theme.TopBar.Height - (2 * PillGap);
        foreach (var item in new[] { ActivitiesButton, StartButton, AppButton, ClockButton, CenterClockButton, QuickSettingsButton, SearchButton, NetworkButton })
        {
            item.CornerRadius = new CornerRadius(HasActivities ? height / 2 : ItemRadius);
            item.Margin = new Thickness(0, HasActivities ? PillGap : 0, 0, HasActivities ? PillGap : 0);
        }
        CenterClockText.FontWeight = HasActivities ? FontWeights.Bold : FontWeights.Medium;
    }

    // Reaching the corner opens it once, and the pointer has to leave before it counts again.
    private void CheckHotCorner(Point pointer)
    {
        var isInside = theme.TopBar.HotCorner && pointer is { X: < CornerSize, Y: < CornerSize };
        if (isInside && !isInCorner) ActivitiesRequested?.Invoke();
        isInCorner = isInside;
    }

    private void RequestCommand(WindowCommand command)
    {
        if (activeWindow is not null) WindowCommandRequested?.Invoke(activeWindow, command);
    }

    private static Brush GetTextBrush(TopBarTheme bar, GlassRenderer glass, Rect region)
    {
        if (bar.TextColor != TopBarTheme.AutomaticColor) return ThemeColors.ToBrush(bar.TextColor);
        return bar.Background != BarBackground.Solid && glass.IsLight(region) ? Brushes.Black : Brushes.White;
    }

    private static Visibility ToVisibility(bool isVisible) => isVisible ? Visibility.Visible : Visibility.Collapsed;
}
