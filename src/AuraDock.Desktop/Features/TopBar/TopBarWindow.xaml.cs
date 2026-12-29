using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Desktop.Features.Docking;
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
    private const double EndMargin = 10;
    private const double PanelEndMargin = 4;
    private const double GlassTintOpacity = 0.16;
    private const double HitTestOpacity = 0.004;

    private readonly WheelSteps wheel = new();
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
        DesktopButton.MouseLeftButtonUp += (_, _) => DesktopRequested?.Invoke();
        SizeChanged += (_, _) => RestorePosition();
        foreach (var button in new[] { NetworkButton, QuickSettingsButton }) ListenToWheel(button);
        MouseRightButtonUp += (_, arguments) =>
        {
            // The icons of the tray have their own menus.
            if (!Tray.IsMouseOver) MenuRequested?.Invoke(Items, this.ToScreenUnits(arguments.GetPosition(this)));
        };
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
    public event Action? DesktopRequested;
    public event Action<int>? VolumeTurned;
    public event Action? MuteRequested;
    public event Action<FrameworkElement, Point>? MenuRequested;
    internal event Action<AppWindow, WindowCommand>? WindowCommandRequested;

    internal void Apply(ShellTheme newTheme)
    {
        theme = newTheme;
        var bar = theme.TopBar;
        var isPanel = theme.HasPanel;
        var isCentered = bar.Clock == ClockPlacement.Center && !isPanel;

        FontFamily = new FontFamily(theme.Appearance.FontFamily);
        FontSize = bar.FontSize;
        WindowButtons.Visibility = ToVisibility(bar.ShowWindowButtons && !isPanel);
        AppButton.Visibility = ToVisibility(bar.ShowActiveApp && !isPanel);
        StartButton.Visibility = ToVisibility(!HasActivities && !isPanel);
        ActivitiesButton.Visibility = ToVisibility(HasActivities);
        DesktopButton.Visibility = ToVisibility(isPanel && bar.ShowDesktopButton);
        Items.Margin = new Thickness(isPanel ? PanelEndMargin : EndMargin, 0, isPanel ? PanelEndMargin : EndMargin, 0);
        // Below the pointer, the name of a button would cover the panel.
        Resources["ToolTipPlace"] = isPanel ? PlacementMode.Top : PlacementMode.Mouse;
        SizeToContent = isPanel ? SizeToContent.Width : SizeToContent.Manual;
        NetworkButton.Visibility = ToVisibility(bar.ShowNetworkAndSound);
        SearchButton.Visibility = ToVisibility(bar.ShowSearch);
        QuickSettingsButton.Visibility = ToVisibility(bar.ShowQuickSettings);
        ClockButton.Visibility = ToVisibility(!isCentered);
        CenterClockButton.Visibility = ToVisibility(isCentered);
        RestorePosition();
        ShapeItems();
        UpdateClock();
    }

    internal void Fit(ShellTheme fitted)
    {
        theme = fitted;
        RestorePosition();
    }

    internal void ApplyBackground(GlassRenderer glass)
    {
        var bar = theme.TopBar;
        if (theme.HasPanel)
        {
            // The dock behind it is already the background.
            Backdrop.Background = null;
            Tint.Background = ThemeColors.ToBrush("#000000", HitTestOpacity);
            Foreground = ThemeColors.ToBrush(bar.TextColor != TopBarTheme.AutomaticColor ? bar.TextColor : DockInk.GetColor(theme.Dock));
            return;
        }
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

    internal void UpdateClock()
    {
        var bar = theme.TopBar;
        var now = DateTime.Now;
        var prefix = isQuiet ? QuietSymbol : "";
        if (theme.HasPanel && bar.ShowDate) ShowClockLines(prefix + ClockFormatter.FormatTime(now, bar), ClockFormatter.FormatDate(now, bar));
        else ClockText.Text = CenterClockText.Text = prefix + ClockFormatter.Format(now, bar);
    }

    // A panel is tall enough for the date to go under the time.
    private void ShowClockLines(string time, string date)
    {
        ClockText.Inlines.Clear();
        ClockText.Inlines.Add(new Run(time) { FontSize = theme.TopBar.FontSize + 1 });
        ClockText.Inlines.Add(new LineBreak());
        ClockText.Inlines.Add(new Run(date) { FontSize = theme.TopBar.FontSize - 1, FontWeight = FontWeights.Normal });
    }

    internal void RestorePosition()
    {
        var dock = theme.Dock;
        var isPanel = theme.HasPanel;
        // In the panel, the width comes from the content.
        if (!isPanel && Width != SystemParameters.PrimaryScreenWidth) Width = SystemParameters.PrimaryScreenWidth;
        var height = isPanel ? dock.Thickness : theme.TopBar.Height;
        var left = isPanel ? SystemParameters.PrimaryScreenWidth - dock.EdgeDistance - ActualWidth : 0;
        var top = isPanel ? SystemParameters.PrimaryScreenHeight - dock.EdgeDistance - dock.Thickness : 0;
        if (Height != height) Height = height;
        if (Left != left) Left = left;
        if (Top != top) Top = top;
    }

    internal void Slide(double offset, TimeSpan duration) =>
        RootOffset.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(theme.HasPanel ? offset : 0, duration) { EasingFunction = new QuadraticEase() });

    private bool HasActivities => theme.TopBar.Menu == BarMenu.Activities && !theme.HasPanel;

    private void ShapeItems()
    {
        var height = Height - (2 * PillGap);
        foreach (var item in new[] { ActivitiesButton, StartButton, AppButton, DesktopButton, ClockButton, CenterClockButton, QuickSettingsButton, SearchButton, NetworkButton })
        {
            item.CornerRadius = new CornerRadius(HasActivities ? height / 2 : ItemRadius);
            item.Margin = new Thickness(0, HasActivities ? PillGap : 0, 0, HasActivities ? PillGap : 0);
        }
        CenterClockText.FontWeight = HasActivities ? FontWeights.Bold : FontWeights.Medium;
    }

    private void ListenToWheel(FrameworkElement button)
    {
        button.MouseWheel += (_, arguments) =>
        {
            if (theme.Mouse.WheelChangesVolume && wheel.Add(arguments.Delta) is var steps and not 0) VolumeTurned?.Invoke(steps);
        };
        button.MouseUp += (_, arguments) =>
        {
            if (theme.Mouse.WheelChangesVolume && arguments.ChangedButton == MouseButton.Middle) MuteRequested?.Invoke();
        };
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
